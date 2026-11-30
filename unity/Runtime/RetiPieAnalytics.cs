using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace RetiPie
{
	/// <summary>
	/// Analytics namespace — fire-and-forget custom events and lifecycle markers.
	/// </summary>
	public static class RetiPieAnalytics
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")] private static extern void RetiPie_AnalyticsTrackEvent(string name, string dataJson);
		[DllImport("__Internal")] private static extern void RetiPie_AnalyticsLoadingProgress(int percent);
		[DllImport("__Internal")] private static extern void RetiPie_AnalyticsGameplayStart();
		[DllImport("__Internal")] private static extern void RetiPie_AnalyticsGameplayRestart();
		[DllImport("__Internal")] private static extern void RetiPie_AnalyticsGameplayStop();
#else
		private static void RetiPie_AnalyticsTrackEvent(string _, string __) { }
		private static void RetiPie_AnalyticsLoadingProgress(int _) { }
		private static void RetiPie_AnalyticsGameplayStart() { }
		private static void RetiPie_AnalyticsGameplayRestart() { }
		private static void RetiPie_AnalyticsGameplayStop() { }
#endif

		/// <summary>
		/// Record a custom event. Data values must be primitives
		/// (string, int, float, bool). Nested dictionaries are not supported.
		/// </summary>
		public static void TrackEvent(string name, Dictionary<string, object> data = null)
		{
			if (string.IsNullOrEmpty(name)) return;
			var json = data == null ? string.Empty : SerializePrimitiveDict(data);
			RetiPie_AnalyticsTrackEvent(name, json);
		}

		/// <summary>Report asset loading progress (0–100).</summary>
		public static void LoadingProgress(int percent)
		{
			var clamped = percent < 0 ? 0 : percent > 100 ? 100 : percent;
			RetiPie_AnalyticsLoadingProgress(clamped);
		}

		/// <summary>Mark the beginning of active gameplay.</summary>
		public static void GameplayStart() => RetiPie_AnalyticsGameplayStart();

		/// <summary>Mark a voluntary new attempt; not first start, automatic reload, or error recovery.</summary>
		public static void GameplayRestart() => RetiPie_AnalyticsGameplayRestart();

		/// <summary>Mark the end of active gameplay.</summary>
		public static void GameplayStop() => RetiPie_AnalyticsGameplayStop();

		private static string SerializePrimitiveDict(Dictionary<string, object> data)
		{
			var sb = new StringBuilder();
			sb.Append('{');
			var first = true;
			foreach (var kv in data)
			{
				if (!first) sb.Append(',');
				first = false;
				sb.Append('"').Append(EscapeJson(kv.Key)).Append('"').Append(':');
				AppendValue(sb, kv.Value);
			}
			sb.Append('}');
			return sb.ToString();
		}

		private static void AppendValue(StringBuilder sb, object value)
		{
			if (value == null)
			{
				sb.Append("null");
				return;
			}
			switch (value)
			{
				case string s:
					sb.Append('"').Append(EscapeJson(s)).Append('"');
					break;
				case bool b:
					sb.Append(b ? "true" : "false");
					break;
				case int i:
					sb.Append(i);
					break;
				case long l:
					sb.Append(l);
					break;
				case float f:
					sb.Append(f.ToString(System.Globalization.CultureInfo.InvariantCulture));
					break;
				case double d:
					sb.Append(d.ToString(System.Globalization.CultureInfo.InvariantCulture));
					break;
				default:
					sb.Append('"').Append(EscapeJson(value.ToString())).Append('"');
					break;
			}
		}

		private static string EscapeJson(string s)
		{
			return s
				.Replace("\\", "\\\\")
				.Replace("\"", "\\\"")
				.Replace("\n", "\\n")
				.Replace("\r", "\\r")
				.Replace("\t", "\\t");
		}
	}
}

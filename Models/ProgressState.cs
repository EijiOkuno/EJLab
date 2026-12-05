namespace EjLab.Models;

/// <summary>
/// 工程・機能の進捗状態（詳細ページのドット色に使う）
/// </summary>
public enum ProgressState
{
	/// <summary>未着手（グレー）</summary>
	Todo,
	/// <summary>進行中（アンバー）</summary>
	InProgress,
	/// <summary>完了（グリーン）</summary>
	Done
}
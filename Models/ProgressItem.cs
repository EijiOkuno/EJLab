namespace EjLab.Models;

/// <summary>
/// 開発工程または機能進捗の1行分
/// </summary>
public class ProgressItem
{
	/// <summary>表示名</summary>
	public string Name { get; set; } = string.Empty;
	
	/// <summary>補足説明（工程用。機能側は空でも可）</summary>
	public string Description { get; set; } = string.Empty;
	
	/// <summary>進捗状態</summary>
	public ProgressState State { get; set; }
	
	/// <summary>画面表示用ラベル（例: 完了 / 進行中）</summary>
	public string StatusLabel { get; set; } = string.Empty;
}
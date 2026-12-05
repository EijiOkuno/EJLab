namespace EjLab.Models;

/// <summary>
/// 開発レポートまたはブログ記事
/// </summary>
public class Article
{
	/// <summary>URL用ID</summary>
	public string Slug { get; set; } = string.Empty;

	/// <summary>記事番号表示（例: R-001 / B-001）</summary>
	public string Number { get; set; } = string.Empty;
	
	/// <summary>タイトル</summary>
	public string Title { get; set; } = string.Empty;
	
	/// <summary>カテゴリ or 紐づくプロジェクト名</summary>
	public string Category { get; set; } = string.Empty;
	
	/// <summary>日付表示用（例: 2026-03-01）</summary>
	public string Date { get; set; } = string.Empty;
	
	/// <summary>本文段落</summary>
	public List<string> Paragraphs { get; set; } = new();
	
	/// <summary>コード例（任意）</summary>
	public string? Code { get; set; }
	
	/// <summary>関連プロジェクト slug（任意）</summary>
	public string? ProjectSlug { get; set; }
	
	/// <summary>表示順（小さいほど新しい想定でも可）</summary>
	public int SortOrder { get; set; }
}
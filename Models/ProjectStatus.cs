namespace EjLab.Models;

/// <summary>
/// プロジェクトの開発状況。
/// JSON では文字列（"Planning" など）として保存し、C# ではこの列挙型に変換する。
/// </summary>
public enum ProjectStatus
{
	/// <summary>企画中</summary>
	Planning,
	/// <summary>開発中</summary>
	InDevelopment,
	/// <summary>完成</summary>
	Completed,
	/// <summary>完成(追加開発)</summary>
	PostRelease
}
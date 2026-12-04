using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EjLab;
using EjLab.Services;

// Blazor WebAssembly ホストを作成する
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// ルートコンポーネントを登録（アプリ本体と <head> 用）
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 静的ファイル取得用 HttpClient（BaseAddress はサイトのルート）
builder.Services.AddScoped(sp =>
	new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// プロジェクト情報サービスを DI コンテナに登録
builder.Services.AddScoped<ProjectService>();

await builder.Build().RunAsync();

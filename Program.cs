using System.Diagnostics;
using System.Security.Cryptography;
using CoenM.ImageHash;
using CoenM.ImageHash.HashAlgorithms;

var hashType = args.Length > 0 ? args[0] : "aHash";

var dHash = new DifferenceHash();
var pHash = new PerceptualHash();
var aHash = new AverageHash();

Func<string, System.IO.Stream> loadImage = path =>
{
    return System.IO.File.OpenRead(path);
};
Func<Stream, ulong> hashAlgorithm = hashType switch
{
    "dHash" => stream => dHash.Hash(stream),
    "pHash" => stream => pHash.Hash(stream),
    "aHash" => stream => aHash.Hash(stream),
    _ => throw new ArgumentException("未知的 hash 類型"),
};
Func<ulong, Stream, double> compareImage = (baseHash, stream2) => CompareHash.Similarity(baseHash, hashAlgorithm(stream2));

// 取星空 Listen 圖當比較基準
ulong baseHash = hashAlgorithm(loadImage("snapshots\\00：00：15.png"));

var similarNames = new List<string>();
Console.WriteLine($"影像雜湊類型: {hashType}");
var results = new List<(string fileName, double similarity)>();
var sw = new Stopwatch();
sw.Start();
foreach (var file in System.IO.Directory.GetFiles("snapshots")) // 2857 張
{
    using var stream = loadImage(file);
    double similarity = compareImage(baseHash, stream);
    results.Add((System.IO.Path.GetFileName(file), similarity));
}
sw.Stop();
Console.WriteLine($"執行時間: {sw.ElapsedMilliseconds:n0} ms");

var similarPics = results.Where(o => o.similarity > 90).ToArray();
Console.WriteLine($"相似圖片張數: {similarPics.Length}");
var similarList = string.Join(", ", similarPics.Select(r => r.fileName));
using var md5 = MD5.Create();
var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(similarList));
var hashString = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
Console.WriteLine("相似圖片列表 MD5: " + hashString);
File.WriteAllLines($"{hashType}.csv", results.Select(r => $"{r.fileName},{r.similarity:f2}"));
function palindromePartition(s, k) {
  const n = s.length;
  // changes[i][j]: letters to change in s[i..j] to make it a palindrome.
  const changes = Array.from({ length: n }, () => new Array(n).fill(0));
  for (let length = 2; length <= n; length++) {
    for (let i = 0; i + length - 1 < n; i++) {
      const j = i + length - 1;
      const inner = length > 2 ? changes[i + 1][j - 1] : 0;
      const ends = s[i] !== s[j] ? 1 : 0;
      changes[i][j] = inner + ends;
    }
  }
  const INF = 1000000;
  // best[end]: fewest changes to cut the first `end` letters into the current number of pieces.
  let best = new Array(n + 1).fill(INF);
  for (let end = 1; end <= n; end++) best[end] = changes[0][end - 1];
  for (let pieces = 2; pieces <= k; pieces++) {
    const row = new Array(n + 1).fill(INF);
    for (let end = pieces; end <= n; end++) {
      for (let start = pieces - 1; start < end; start++) {
        // The last piece is s[start..end-1]. The letters before it form one piece fewer.
        const before = best[start];
        const price = changes[start][end - 1];
        const total = before + price;
        row[end] = Math.min(row[end], total);
      }
    }
    best = row;
  }
  return best[n];
}

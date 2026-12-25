function numberOfArrays(s, k) {
  const MOD = 1000000007;
  const n = s.length;
  const ways = new Array(n + 1).fill(0); // ways[i]: how many lists print the first i digits
  ways[0] = 1;
  for (let end = 1; end <= n; end++) {
    let total = 0;
    for (let start = 0; start < end; start++) {
      if (s[start] === '0' || end - start > String(k).length) continue;
      const piece = Number(s.substring(start, end)); // the last number of the list
      if (piece <= k) {
        total = (total + ways[start]) % MOD;
      }
    }
    ways[end] = total;
  }
  return ways[n];
}

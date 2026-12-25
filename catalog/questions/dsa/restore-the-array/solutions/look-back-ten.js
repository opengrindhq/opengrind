function numberOfArrays(s, k) {
  const MOD = 1000000007;
  const n = s.length;
  // A number with more digits than k is bigger than k, so no piece is longer than this.
  const longest = String(k).length;
  const ways = new Array(n + 1).fill(0); // ways[i]: how many lists print the first i digits
  ways[0] = 1;
  for (let end = 1; end <= n; end++) {
    for (let length = 1; length <= Math.min(longest, end); length++) {
      const start = end - length;
      if (s[start] === '0') continue;
      const piece = Number(s.substring(start, end)); // the last number of the list
      if (piece > k) continue;
      ways[end] = (ways[end] + ways[start]) % MOD;
    }
  }
  return ways[n];
}

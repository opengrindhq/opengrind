function findMaxForm(strs, m, n) {
  // best[z][o]: the most strings that fit into z zeros and o ones.
  const best = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
  for (const s of strs) {
    let zeros = 0;
    for (const c of s) {
      if (c === "0") zeros++;
    }
    const ones = s.length - zeros;
    // Walking down keeps each string to one use.
    for (let z = m; z >= zeros; z--) {
      for (let o = n; o >= ones; o--) {
        best[z][o] = Math.max(best[z][o], best[z - zeros][o - ones] + 1);
      }
    }
  }
  return best[m][n];
}

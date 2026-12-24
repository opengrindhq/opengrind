function findMaxForm(strs, m, n) {
  // best[z][o]: the most strings that fit in z zeros and o ones, using the strings seen so far.
  const best = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
  for (const s of strs) {
    let zeros = 0;
    for (const c of s) {
      if (c === "0") zeros++;
    }
    const ones = s.length - zeros;
    // Going down on both limits keeps each string to one use: the boxes it reads are not updated yet.
    for (let z = m; z >= zeros; z--) {
      const leftZeros = z - zeros;
      for (let o = n; o >= ones; o--) {
        const leftOnes = o - ones;
        const leave = best[z][o];
        const rest = best[leftZeros][leftOnes];
        const take = rest + 1;
        if (take > leave) best[z][o] = take;
      }
    }
  }
  return best[m][n];
}

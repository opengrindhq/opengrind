function maximumStrength(nums, k) {
  const NEG = -Infinity;
  const finished = new Array(k + 1).fill(NEG);
  const openNow = new Array(k + 1).fill(NEG);
  finished[0] = 0;
  for (const x of nums) {
    for (let j = k; j >= 1; j--) {
      const weight = j % 2 === 1 ? k - j + 1 : -(k - j + 1);
      const start = Math.max(openNow[j], finished[j - 1]);
      if (start > NEG) openNow[j] = start + weight * x;
      finished[j] = Math.max(finished[j], openNow[j]);
    }
  }
  return finished[k];
}

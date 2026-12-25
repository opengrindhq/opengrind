function minimumDifference(nums) {
  const total = nums.reduce((acc, x) => acc + x, 0);
  const n = nums.length >> 1;
  // The positions of the first group, always in rising order.
  const first = Array.from({ length: n }, (_, i) => i);
  let best = null;
  while (true) {
    let firstSum = 0;
    for (const i of first) firstSum += nums[i];
    const secondSum = total - firstSum;
    const gap = Math.abs(firstSum - secondSum);
    if (best === null || gap < best) best = gap;
    // Move on to the next choice: raise the last position that still can be raised.
    let p = n - 1;
    while (p >= 0 && first[p] === n + p) p--;
    if (p < 0) break;
    first[p]++;
    for (let q = p + 1; q < n; q++) first[q] = first[q - 1] + 1;
  }
  return best;
}

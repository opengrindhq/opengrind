function minimumTime(nums1, nums2, x) {
  const n = nums1.length;
  let totalStart = 0;
  let totalStep = 0;
  const items = [];
  for (let i = 0; i < n; i++) {
    totalStart += nums1[i];
    totalStep += nums2[i];
    items.push([nums2[i], nums1[i]]);
  }
  items.sort((p, q) => q[0] - p[0]);

  const NONE = -Infinity;
  const bestSaving = (t) => {
    const saving = new Array(t + 1).fill(NONE);
    saving[0] = 0;
    for (const [step, start] of items) {
      for (let j = t; j >= 1; j--) {
        if (saving[j - 1] === NONE) continue;
        const gain = saving[j - 1] + start + step * (t - j + 1);
        if (gain > saving[j]) saving[j] = gain;
      }
    }
    return Math.max(...saving);
  };
  const enough = (t) => totalStart + t * totalStep - bestSaving(t) <= x;

  if (enough(0)) return 0;
  if (!enough(n)) return -1;
  let low = 0;
  let high = n;
  while (high - low > 1) {
    const mid = Math.floor((low + high) / 2);
    if (enough(mid)) high = mid;
    else low = mid;
  }
  return high;
}

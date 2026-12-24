function minKBitFlips(nums, k) {
  const n = nums.length;
  const flipped = new Uint8Array(n);
  let activeFlips = 0;
  let ans = 0;
  for (let i = 0; i < n; i++) {
    if (i >= k) {
      activeFlips ^= flipped[i - k];
    }
    const current = nums[i] ^ activeFlips;
    if (current === 0) {
      if (i + k > n) {
        return -1;
      }
      flipped[i] = 1;
      activeFlips ^= 1;
      ans++;
    }
  }
  return ans;
}

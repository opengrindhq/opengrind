function minKBitFlips(nums, k) {
  const arr = nums.slice();
  const n = arr.length;
  let ans = 0;
  for (let i = 0; i < n; i++) {
    if (arr[i] === 0) {
      if (i + k > n) {
        return -1;
      }
      for (let j = i; j < i + k; j++) {
        arr[j] ^= 1;
      }
      ans++;
    }
  }
  return ans;
}

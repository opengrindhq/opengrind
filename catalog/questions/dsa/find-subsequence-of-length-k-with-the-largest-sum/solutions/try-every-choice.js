function maxSubsequence(nums, k) {
  const n = nums.length;
  let best = null;
  let best_sum = null;
  // Every way to choose k positions, each written from left to right, starting with the first k.
  const pick = Array.from({ length: k }, (_, i) => i);
  while (true) {
    let total = 0;
    for (const i of pick) total += nums[i];
    if (best_sum === null || total > best_sum) {
      best_sum = total;
      best = [...pick];
    }
    // The next choice: raise the last position that still can go up, and restart the ones after it.
    let j = k - 1;
    while (j >= 0 && pick[j] === n - k + j) j--;
    if (j < 0) break;
    pick[j]++;
    for (let m = j + 1; m < k; m++) pick[m] = pick[m - 1] + 1;
  }
  return best.map((i) => nums[i]);
}

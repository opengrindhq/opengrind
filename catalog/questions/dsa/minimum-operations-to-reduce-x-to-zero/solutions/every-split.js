function minOperations(nums, x) {
  const n = nums.length;
  const prefix = [0]; // prefix[k] is the sum of the first k values
  for (const value of nums) prefix.push(prefix[prefix.length - 1] + value);

  let best = -1;
  for (let left = 0; left <= n; left++) {
    if (prefix[left] > x) break;
    const start = left; // what is left over starts here
    const need = x - prefix[left];
    let takenRight = 0;
    for (let right = 0; right <= n - start; right++) {
      const firstRight = n - right; // the values from here on are taken from the right
      if (right > 0) takenRight += nums[firstRight];
      if (takenRight === need) {
        const ops = left + right;
        if (best === -1 || ops < best) best = ops;
      }
      if (takenRight > need) break;
    }
  }
  return best;
}

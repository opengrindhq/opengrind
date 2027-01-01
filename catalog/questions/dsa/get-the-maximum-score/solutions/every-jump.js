function maxSum(nums1, nums2) {
  const MOD = 1000000007;
  const place = {
    1: new Map(nums1.map((value, at) => [value, at])),
    2: new Map(nums2.map((value, at) => [value, at])),
  };

  // The best a path can still collect, reading nums1 (row 1) or nums2 (row 2) from place start.
  function follow(row, start) {
    const nums = row === 1 ? nums1 : nums2;
    const other = 3 - row;
    let total = 0;
    let rest = 0;
    for (let at = start; at < nums.length; at++) {
      const value = nums[at];
      total += value;
      if (place[other].has(value)) {
        const stay = follow(row, at + 1);
        const jump = follow(other, place[other].get(value) + 1);
        rest = Math.max(stay, jump);
        break;
      }
    }
    const path = total + rest;
    return path;
  }

  const first = follow(1, 0);
  const second = follow(2, 0);
  return Math.max(first, second) % MOD;
}

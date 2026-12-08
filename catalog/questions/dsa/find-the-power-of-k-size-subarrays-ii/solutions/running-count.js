function resultsArray(nums, k) {
  const results = [];
  let streak = 0; // how many values in a row, ending here, each rose by exactly one
  for (let i = 0; i < nums.length; i++) {
    streak = i > 0 && nums[i] === nums[i - 1] + 1 ? streak + 1 : 1;
    if (i >= k - 1) results.push(streak >= k ? nums[i] : -1);
  }
  return results;
}

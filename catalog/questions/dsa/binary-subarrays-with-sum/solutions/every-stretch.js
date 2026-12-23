function numSubarraysWithSum(nums, goal) {
  let answer = 0;
  for (let start = 0; start < nums.length; start++) {
    let total = 0;
    for (let end = start; end < nums.length; end++) {
      total += nums[end];  // the sum of the stretch from start to end
      if (total === goal) answer++;
    }
  }
  return answer;
}

function searchRange(nums, target) {
  const positions = [];
  for (let i = 0; i < nums.length; i++) {
    const value = nums[i];
    if (value === target) {
      positions.push(i);
    }
  }
  if (positions.length === 0) return [-1, -1];
  return [positions[0], positions[positions.length - 1]];
}

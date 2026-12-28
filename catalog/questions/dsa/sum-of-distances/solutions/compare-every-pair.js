function distance(nums) {
  const arr = [];
  for (let i = 0; i < nums.length; i++) {
    let total = 0;
    for (let j = 0; j < nums.length; j++) {
      if (nums[j] === nums[i]) total += Math.abs(i - j);  // adds 0 when j is i itself
    }
    arr.push(total);
  }
  return arr;
}

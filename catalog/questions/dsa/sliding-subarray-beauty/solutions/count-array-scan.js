function getSubarrayBeauty(nums, k, x) {
  const tally = new Array(101).fill(0);
  const beauties = [];
  for (let i = 0; i < nums.length; i++) {
    tally[nums[i] + 50]++;
    if (i >= k) tally[nums[i - k] + 50]--;
    if (i >= k - 1) {
      let beauty = 0, running = 0;
      for (let index = 0; index < 50; index++) {  // the negative values, -50 up to -1
        running += tally[index];
        if (running >= x) {
          beauty = index - 50;
          break;
        }
      }
      beauties.push(beauty);
    }
  }
  return beauties;
}

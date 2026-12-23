function getSubarrayBeauty(nums, k, x) {
  // tally[v + 50] counts the values equal to v in the current run, for v from -50 to 50.
  const tally = new Array(101).fill(0);
  const beauties = [];
  for (let i = 0; i < nums.length; i++) {
    const start = Math.max(0, i - k + 1);  // the run is nums[start..i]
    const entering = nums[i];
    tally[entering + 50]++;
    if (i >= k) {
      const leaving = nums[start - 1];
      tally[leaving + 50]--;
    }
    if (i >= k - 1) {
      let beauty = 0, total = 0;
      for (let index = 0; index < 50; index++) {  // the negative values, -50 up to -1
        total += tally[index];
        if (total >= x) {
          beauty = index - 50;
          break;
        }
      }
      beauties.push(beauty);
    }
  }
  return beauties;
}

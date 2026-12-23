function getSubarrayBeauty(nums, k, x) {
  const beauties = [];
  for (let start = 0; start + k <= nums.length; start++) {
    const negatives = nums.slice(start, start + k).filter((value) => value < 0);
    negatives.sort((a, b) => a - b);
    const count = negatives.length;
    const beauty = count >= x ? negatives[x - 1] : 0;
    beauties.push(beauty);
  }
  return beauties;
}

function maxStrength(nums) {
  const positives = nums.filter((x) => x > 0);
  const negatives = nums.filter((x) => x < 0).sort((a, b) => a - b); // largest size first
  // Leave out the smallest size: the product loses the least.
  if (negatives.length % 2 === 1) negatives.pop();
  const chosen = positives.concat(negatives);
  if (chosen.length === 0) {
    // Nothing is kept: a zero beats a lone negative. With no zero, the list is that one score.
    return nums.includes(0) ? 0 : Math.max(...nums);
  }
  return chosen.reduce((product, x) => product * x, 1);
}

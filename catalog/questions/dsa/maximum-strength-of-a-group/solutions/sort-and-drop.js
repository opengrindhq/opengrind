function maxStrength(nums) {
  const positives = nums.filter((x) => x > 0);
  const negatives = nums.filter((x) => x < 0).sort((a, b) => a - b); // most negative first
  // Leave out the negative closest to zero: it costs the least size.
  if (negatives.length % 2 === 1) negatives.pop();
  const chosen = positives.concat(negatives);
  if (chosen.length === 0) {
    // Nothing positive and no pair of negatives: a zero beats any negative value.
    return nums.includes(0) ? 0 : Math.max(...nums);
  }
  return chosen.reduce((product, x) => product * x, 1);
}

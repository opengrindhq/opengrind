function rob(nums) {
  let taken = 0, skipped = 0;
  for (const money of nums) {
    const nextSkipped = Math.max(taken, skipped);
    taken = skipped + money;
    skipped = nextSkipped;
  }
  return Math.max(taken, skipped);
}

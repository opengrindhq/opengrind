function fairCandySwap(aliceSizes, bobSizes) {
  const aliceTotal = aliceSizes.reduce((sum, size) => sum + size, 0);
  const bobTotal = bobSizes.reduce((sum, size) => sum + size, 0);
  const gap = aliceTotal - bobTotal;
  const halfGap = gap / 2;
  const bobSet = new Set(bobSizes);
  for (const a of aliceSizes) {
    const needed = a - halfGap;
    const inBob = bobSet.has(needed);
    if (inBob) return [a, needed];
  }
  return [];
}

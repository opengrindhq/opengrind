function fairCandySwap(aliceSizes, bobSizes) {
  const aliceTotal = aliceSizes.reduce((sum, size) => sum + size, 0);
  const bobTotal = bobSizes.reduce((sum, size) => sum + size, 0);
  const gap = aliceTotal - bobTotal;
  for (const a of aliceSizes) {
    for (const b of bobSizes) {
      // Alice loses a - b and Bob gains it, so the gap closes by twice that.
      const moved = a - b;
      const closes = 2 * moved;
      if (closes === gap) return [a, b];
    }
  }
  return [];
}

function fairCandySwap(aliceSizes, bobSizes) {
  const sumA = aliceSizes.reduce((s, x) => s + x, 0);
  const sumB = bobSizes.reduce((s, y) => s + y, 0);
  const halfGap = (sumA - sumB) / 2;
  const bobSet = new Set(bobSizes);
  for (const a of aliceSizes) {
    if (bobSet.has(a - halfGap)) return [a, a - halfGap];
  }
  return [];
}

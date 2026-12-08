function canThreePartsEqualSum(arr) {
  const total = arr.reduce((a, b) => a + b, 0);
  if (total % 3 !== 0) return false;
  const target = total / 3;
  let running = 0;
  let cuts = 0;
  // The last element is never a cut: the third part must be non-empty.
  for (let i = 0; i + 1 < arr.length; i++) {
    running += arr[i];
    if (running === target) {
      cuts++;
      running = 0;
    }
  }
  return cuts >= 2;
}

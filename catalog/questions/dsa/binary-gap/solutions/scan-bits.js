function binaryGap(n) {
  let best = 0;
  let last = -1;
  let position = 0;
  while (n > 0) {
    const bit = n & 1;
    if (bit) {
      if (last >= 0) {
        const distance = position - last;
        best = Math.max(best, distance);
      }
      last = position;
    }
    n >>= 1;
    position++;
  }
  return best;
}

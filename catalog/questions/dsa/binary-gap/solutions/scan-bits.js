function binaryGap(n) {
  let best = 0;
  let last = -1;
  let position = 0;
  while (n > 0) {
    if (n & 1) {
      if (last >= 0) best = Math.max(best, position - last);
      last = position;
    }
    n >>= 1;
    position++;
  }
  return best;
}

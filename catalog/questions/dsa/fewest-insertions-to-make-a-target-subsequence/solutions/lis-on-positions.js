function fewestInsertions(target, arr) {
  const position = new Map();
  target.forEach((value, i) => position.set(value, i));
  const tails = [];
  for (const value of arr) {
    if (!position.has(value)) continue;
    const p = position.get(value);
    let lo = 0;
    let hi = tails.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      if (tails[mid] < p) lo = mid + 1;
      else hi = mid;
    }
    tails[lo] = p;
  }
  return target.length - tails.length;
}

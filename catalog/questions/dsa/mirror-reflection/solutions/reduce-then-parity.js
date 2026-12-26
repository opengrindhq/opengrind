function mirrorReflection(p, q) {
  // Euclid's algorithm: the leftover of each division replaces the larger number.
  let common = p;
  let rest = q;
  while (rest !== 0) {
    const leftover = common % rest;
    common = rest;
    rest = leftover;
  }
  // The reduced counts are the trips across and the rooms up to the first corner.
  const across = p / common;
  const up = q / common;
  if (across % 2 === 0) return 2;
  if (up % 2 === 0) return 0;
  return 1;
}

function mirrorReflection(p, q) {
  // Euclid's algorithm for the greatest common divisor.
  let common = p;
  let rest = q;
  while (rest !== 0) {
    const next = common % rest;
    common = rest;
    rest = next;
  }
  // The reduced counts are the widths across and up to the first corner.
  const across = p / common;
  const up = q / common;
  if (across % 2 === 0) return 2;
  if (up % 2 === 0) return 0;
  return 1;
}

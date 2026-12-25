function mirrorReflection(p, q) {
  // Let the beam run straight on through copies of the room, one trip across at a time, until it lands on a corner.
  let across = 1;
  let height = q;
  while (height % p !== 0) {
    across += 1;
    height = across * q;
  }
  const up = height / p;
  const east = across % 2 === 1;
  const north = up % 2 === 1;
  if (east && north) return 1;
  if (east) return 0;
  return 2;
}

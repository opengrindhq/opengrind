function minMovesToCaptureTheQueen(a, b, c, d, e, f) {
  const between = (x, lo, hi) => Math.min(lo, hi) < x && x < Math.max(lo, hi);
  const rookSeesQueen = (a === e && !(c === a && between(d, b, f))) || (b === f && !(d === b && between(c, a, e)));
  const bishopSeesQueen =
    Math.abs(c - e) === Math.abs(d - f) && !(between(a, c, e) && (a - c) * (f - d) === (b - d) * (e - c));
  return rookSeesQueen || bishopSeesQueen ? 1 : 2;
}

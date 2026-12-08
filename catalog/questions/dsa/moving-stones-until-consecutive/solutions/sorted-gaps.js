function numMovesStones(a, b, c) {
  const [x, y, z] = [a, b, c].sort((p, q) => p - q);
  const most = z - x - 2;
  let least;
  if (z - x === 2) {
    least = 0;
  } else if (y - x <= 2 || z - y <= 2) {
    least = 1;
  } else {
    least = 2;
  }
  return [least, most];
}

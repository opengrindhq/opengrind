function isBoomerang(points) {
  // How far across, and how far up, from one point to another.
  const step = (start, end) => [end[0] - start[0], end[1] - start[1]];

  const [first, second, third] = points;
  const [across2, up2] = step(first, second);
  const [across3, up3] = step(first, third);
  // Both steps run along one line exactly when these two match. No division, so a zero is fine.
  const product1 = across2 * up3;
  const product2 = across3 * up2;
  const straight = product1 === product2;
  return !straight;
}

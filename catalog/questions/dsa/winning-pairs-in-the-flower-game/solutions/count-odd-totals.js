function flowerGame(n, m) {
  // Ana takes the last flower exactly when x + y is odd: odd x with even y, or even x with odd y.
  const oddX = Math.floor((n + 1) / 2), evenX = Math.floor(n / 2);
  const oddY = Math.floor((m + 1) / 2), evenY = Math.floor(m / 2);
  return oddX * evenY + evenX * oddY;
}

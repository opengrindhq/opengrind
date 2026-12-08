function flowerGame(n, m) {
  // Ana wins exactly when x + y is odd: odd x with even y, or even x with odd y.
  const oddN = Math.floor((n + 1) / 2), evenN = Math.floor(n / 2);
  const oddM = Math.floor((m + 1) / 2), evenM = Math.floor(m / 2);
  return oddN * evenM + evenN * oddM;
}

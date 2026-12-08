function minimumSum(n, k) {
  const small = Math.min(n, Math.floor(k / 2));
  const rest = n - small;
  return small * (small + 1) / 2 + rest * k + rest * (rest - 1) / 2;
}

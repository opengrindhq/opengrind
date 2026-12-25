function xorOperation(n, start) {
  let result = 0;
  for (let i = 0; i < n; i++) {
    const value = start + 2 * i;
    result ^= value;
  }
  return result;
}

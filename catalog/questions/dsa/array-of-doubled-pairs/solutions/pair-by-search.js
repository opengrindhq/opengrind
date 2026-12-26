function canReorderDoubled(arr) {
  const order = [...arr].sort((a, b) => Math.abs(a) - Math.abs(b));
  const rest = [...order];
  while (rest.length > 0) {
    const small = rest.shift();
    const twice = 2 * small;
    const found = rest.indexOf(twice);
    if (found === -1) return false;
    rest.splice(found, 1);
  }
  return true;
}

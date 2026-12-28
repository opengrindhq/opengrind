function readsSameInBase(x, base) {
  const digits = [];
  while (x > 0) {
    digits.push(x % base);
    x = Math.floor(x / base);
  }
  for (let i = 0, j = digits.length - 1; i < j; i++, j--) {
    if (digits[i] !== digits[j]) return false;
  }
  return true;
}

function kMirror(k, n) {
  let total = 0;
  let x = 0;
  for (let found = 1; found <= n; found++) {
    // Test every integer after the last one kept, in both bases.
    x++;
    while (!(readsSameInBase(x, 10) && readsSameInBase(x, k))) x++;
    total += x;
  }
  return total;
}

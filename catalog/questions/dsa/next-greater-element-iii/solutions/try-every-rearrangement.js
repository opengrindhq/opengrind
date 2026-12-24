function build(digits, used, placed, value, made) {
  if (placed === digits.length) {
    made.push(value);
    return;
  }
  for (let k = 0; k < digits.length; k++) {
    if (used[k]) continue;
    used[k] = true;
    build(digits, used, placed + 1, value * 10 + Number(digits[k]), made);
    used[k] = false;
  }
}

function nextGreaterElement(n) {
  const limit = 2147483647;
  const digits = String(n);
  const made = [];
  build(digits, new Array(digits.length).fill(false), 0, 0, made);
  let best = null;
  for (const value of made) {
    if (value > n && (best === null || value < best)) best = value;
  }
  if (best === null || best > limit) return -1;
  return best;
}

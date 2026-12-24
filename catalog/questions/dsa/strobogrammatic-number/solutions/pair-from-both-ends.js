function isStrobogrammatic(num) {
  const turn = { '0': '0', '1': '1', '6': '9', '8': '8', '9': '6' };
  let lo = 0;
  let hi = num.length - 1;
  while (lo <= hi) {
    const digit = num[lo];
    const opposite = num[hi];
    const partner = turn[digit]; // undefined when the digit can't be turned
    if (partner !== opposite) return false;
    lo++;
    hi--;
  }
  return true;
}

function isStrobogrammatic(num) {
  const turn = { '0': '0', '1': '1', '6': '9', '8': '8', '9': '6' };
  let lo = 0;
  let hi = num.length - 1;
  while (lo <= hi) {
    if (turn[num[lo]] !== num[hi]) return false;
    lo++;
    hi--;
  }
  return true;
}

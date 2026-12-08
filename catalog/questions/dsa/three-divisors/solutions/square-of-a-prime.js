function isThree(n) {
  let root = 0;
  while ((root + 1) * (root + 1) <= n) {
    root++;
  }
  if (root * root !== n || root < 2) return false;
  for (let d = 2; d < root; d++) {
    if (root % d === 0) return false;
  }
  return true;
}

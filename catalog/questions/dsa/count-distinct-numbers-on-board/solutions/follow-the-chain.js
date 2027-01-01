function distinctIntegers(n) {
  let count = 1;
  let x = n;
  while (x > 2) {
    const below = x - 1; // x % below is 1, so x writes below
    count += 1;
    x = below;
  }
  return count;
}

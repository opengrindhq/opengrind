function nthRoot(n, m) {
  let x = 1;
  while (true) {
    let power = 1;
    for (let times = 1; times <= n; times++) power *= x;
    if (power === m) return x;
    if (power > m) return -1;
    x++;
  }
}

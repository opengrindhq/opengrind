function smallestNumber(n, t) {
  for (let x = n; ; x++) {
    let product = 1;
    for (const digit of String(x)) {
      product *= Number(digit);
    }
    if (product % t === 0) {
      return x;
    }
  }
}

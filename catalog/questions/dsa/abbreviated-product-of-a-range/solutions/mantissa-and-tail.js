function abbreviateProduct(left, right) {
  let twos = 0, fives = 0, power = 0, mantissa = 1.0;
  for (let k = left; k <= right; k++) {
    let x = k;
    while (x % 2 === 0) {
      x /= 2;
      twos++;
    }
    while (x % 5 === 0) {
      x /= 5;
      fives++;
    }
    mantissa *= k;
    while (mantissa >= 10.0) {
      mantissa /= 10.0;
      power++;
    }
  }
  const zeros = Math.min(twos, fives);
  const digits = power + 1 - zeros;
  if (digits <= 10) {
    let rest = 1;
    for (let k = left; k <= right; k++) {
      let x = k;
      while (x % 2 === 0) x /= 2;
      while (x % 5 === 0) x /= 5;
      rest *= x;
    }
    for (let i = 0; i < twos - zeros; i++) rest *= 2;
    for (let i = 0; i < fives - zeros; i++) rest *= 5;
    return `${rest}e${zeros}`;
  }
  const firstFive = String(Math.floor(mantissa * 10000 + 1e-6));
  let tail = 1;
  for (let k = left; k <= right; k++) {
    let x = k;
    while (x % 2 === 0) x /= 2;
    while (x % 5 === 0) x /= 5;
    tail = (tail * x) % 100000;
  }
  for (let i = 0; i < twos - zeros; i++) tail = (tail * 2) % 100000;
  for (let i = 0; i < fives - zeros; i++) tail = (tail * 5) % 100000;
  const lastFive = String(tail).padStart(5, "0");
  return `${firstFive}...${lastFive}e${zeros}`;
}

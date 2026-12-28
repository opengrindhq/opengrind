function minInteger(num, k) {
  const digits = num.split("");
  const n = digits.length;
  for (let i = 0; i < n; i++) {
    // Any digit within k places ahead of position i can be brought to i.
    const end = Math.min(n, i + k + 1);
    let j = i;
    for (let t = i + 1; t < end; t++) {
      if (digits[t] < digits[j]) j = t;
    }
    const smallest = digits[j];
    const cost = j - i;
    digits.splice(j, 1);
    digits.splice(i, 0, smallest);
    k -= cost;
    if (k === 0) break;
  }
  return digits.join("");
}

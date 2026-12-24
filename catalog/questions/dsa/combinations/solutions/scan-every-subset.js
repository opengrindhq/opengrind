function combine(n, k) {
  const result = [];
  for (let mask = 0; mask < 1 << n; mask++) {
    // bits[i] is "1" when this subset holds the number i + 1.
    const bits = [];
    let size = 0;
    for (let i = 0; i < n; i++) {
      bits.push((mask >> i) & 1 ? "1" : "0");
      if (bits[i] === "1") size++;
    }
    if (size === k) {
      const chosen = [];
      for (let i = 0; i < n; i++) {
        if (bits[i] === "1") chosen.push(i + 1);
      }
      result.push(chosen);
    }
  }
  return result;
}

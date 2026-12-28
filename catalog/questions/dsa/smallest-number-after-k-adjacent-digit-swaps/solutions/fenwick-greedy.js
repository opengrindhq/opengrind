function minInteger(num, k) {
  const n = num.length;
  // Fenwick tree over the original positions: 1 while the digit there is still unplaced.
  const tree = new Array(n + 1).fill(0);
  const update = (i, delta) => {
    for (let j = i + 1; j <= n; j += j & -j) tree[j] += delta;
  };
  const unplacedBefore = (p) => {
    let total = 0;
    for (let j = p; j > 0; j -= j & -j) total += tree[j];
    return total;
  };

  // Original positions of each digit, earliest first. head[d] is the next one to place.
  const where = Array.from({ length: 10 }, () => []);
  const head = new Array(10).fill(0);
  for (let i = 0; i < n; i++) {
    update(i, 1);
    where[num.charCodeAt(i) - 48].push(i);
  }

  let out = "";
  for (let step = 0; step < n; step++) {
    for (let d = 0; d < 10; d++) {
      if (head[d] < where[d].length) {
        const p = where[d][head[d]];
        const cost = unplacedBefore(p);
        const affordable = cost <= k;
        if (affordable) {
          k -= cost;
          head[d] += 1;
          update(p, -1);
          out += String(d);
          break;
        }
      }
    }
  }
  return out;
}

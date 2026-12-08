function longestDupSubstring(s) {
  const n = s.length;
  let rank = Array.from({ length: n }, (_, i) => s.charCodeAt(i));
  const order = Array.from({ length: n }, (_, i) => i);
  for (let step = 1; ; step *= 2) {
    const r = rank;
    const st = step;
    const cmp = (a, b) => {
      if (r[a] !== r[b]) return r[a] - r[b];
      const ra = a + st < n ? r[a + st] : -1;
      const rb = b + st < n ? r[b + st] : -1;
      return ra - rb;
    };
    order.sort(cmp);
    const fresh = new Array(n);
    fresh[order[0]] = 0;
    for (let idx = 1; idx < n; idx++) {
      fresh[order[idx]] = fresh[order[idx - 1]] + (cmp(order[idx - 1], order[idx]) < 0 ? 1 : 0);
    }
    rank = fresh;
    if (rank[order[n - 1]] === n - 1) break;
  }

  const where = new Array(n);
  order.forEach((start, idx) => {
    where[start] = idx;
  });
  const shared = new Array(n).fill(0);
  let h = 0;
  for (let i = 0; i < n; i++) {
    if (where[i] > 0) {
      const j = order[where[i] - 1];
      while (i + h < n && j + h < n && s[i + h] === s[j + h]) h++;
      shared[where[i]] = h;
      if (h > 0) h--;
    } else {
      h = 0;
    }
  }

  let best = 0, at = 0;
  for (let idx = 1; idx < n; idx++) {
    if (shared[idx] > best) {
      best = shared[idx];
      at = order[idx];
    }
  }
  return s.substring(at, at + best);
}

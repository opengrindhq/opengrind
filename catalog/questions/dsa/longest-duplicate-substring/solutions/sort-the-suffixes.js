function longestDupSubstring(s) {
  const n = s.length;
  // Sort the starting positions by the suffix that begins there. Each round ranks twice as many letters.
  let rank = Array.from({ length: n }, (_, i) => s.charCodeAt(i));
  const order = Array.from({ length: n }, (_, i) => i);
  for (let step = 1; ; step *= 2) {
    const front = rank;
    const back = front.map((_, i) => (i + step < n ? front[i + step] : -1));
    const compare = (a, b) => (front[a] !== front[b] ? front[a] - front[b] : back[a] - back[b]);
    order.sort(compare);
    const fresh = new Array(n).fill(0);
    for (let idx = 1; idx < n; idx++) {
      const a = order[idx - 1], b = order[idx];
      fresh[b] = fresh[a] + (compare(a, b) < 0 ? 1 : 0);
    }
    rank = fresh;
    if (rank[order[n - 1]] === n - 1) break;
  }

  // Measure how many letters each suffix shares with the one just above it (Kasai's method).
  const where = new Array(n);
  order.forEach((start, idx) => {
    where[start] = idx;
  });
  const shared = new Array(n).fill(0);
  let h = 0;
  for (let i = 0; i < n; i++) {
    const place = where[i];
    if (place > 0) {
      const j = order[place - 1];
      while (i + h < n && j + h < n && s[i + h] === s[j + h]) h++;
      shared[place] = h;
      if (h > 0) h--;
    } else {
      h = 0;
    }
  }

  let best = 0, at = 0;
  for (let idx = 1; idx < n; idx++) {
    const length = shared[idx];
    if (length > best) {
      best = length;
      at = order[idx];
    }
  }
  return s.substring(at, at + best);
}

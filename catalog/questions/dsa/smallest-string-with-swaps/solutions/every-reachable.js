function smallestStringWithSwaps(s, pairs) {
  const seen = new Set([s]);
  const queue = [s];
  let best = s;
  for (let head = 0; head < queue.length; head++) {
    const cur = queue[head];
    if (cur < best) best = cur;
    const found = []; // strings this one reaches first
    for (const [a, b] of pairs) {
      const chars = cur.split("");
      [chars[a], chars[b]] = [chars[b], chars[a]];
      const nxt = chars.join("");
      if (!seen.has(nxt)) {
        seen.add(nxt);
        queue.push(nxt);
        found.push(nxt);
      }
    }
  }
  return best;
}

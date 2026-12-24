function longestTwoDistinct(s) {
  const counts = new Map();
  let left = 0;
  let best = 0;
  for (let right = 0; right < s.length; right++) {
    const ch = s[right];
    counts.set(ch, (counts.get(ch) || 0) + 1);
    while (counts.size > 2) {
      const out = s[left];
      counts.set(out, counts.get(out) - 1);
      if (counts.get(out) === 0) counts.delete(out);
      left++;
    }
    const length = right - left + 1;
    best = Math.max(best, length);
  }
  return best;
}

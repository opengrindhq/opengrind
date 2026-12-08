function longestTwoDistinct(s) {
  const counts = new Map();
  let left = 0;
  let best = 0;
  for (let right = 0; right < s.length; right++) {
    const ch = s[right];
    counts.set(ch, (counts.get(ch) || 0) + 1);
    while (counts.size > 2) {
      const out = s[left];
      const left_count = counts.get(out) - 1;
      if (left_count === 0) counts.delete(out);
      else counts.set(out, left_count);
      left++;
    }
    best = Math.max(best, right - left + 1);
  }
  return best;
}

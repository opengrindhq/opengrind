function getSmallestString(s) {
  let best = s;
  for (let i = 0; i + 1 < s.length; i++) {
    const left = s[i];
    const right = s[i + 1];
    const sameParity = (Number(left) - Number(right)) % 2 === 0;
    let candidate = s;
    if (sameParity) {
      candidate = s.slice(0, i) + right + left + s.slice(i + 2);
    }
    if (candidate < best) {
      best = candidate;
    }
  }
  return best;
}

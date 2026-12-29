function canConvertString(s, t, k) {
  if (s.length !== t.length) return false;
  const used = new Set(); // the move numbers already handed out
  for (let i = 0; i < s.length; i++) {
    const d = (t.charCodeAt(i) - s.charCodeAt(i) + 26) % 26;
    if (d === 0) continue;
    let lap = 0; // how many times we have gone 26 moves further on
    let move = d;
    while (used.has(move)) {
      lap++;
      move = d + 26 * lap;
    }
    if (move > k) return false;
    used.add(move);
  }
  return true;
}

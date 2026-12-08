function movesToStamp(stamp, target) {
  const m = stamp.length, n = target.length, last = n - m;
  const board = target.split("");
  // matches[s]: how many spots of the window at s already fit the stamp or are question marks.
  const matches = new Array(last + 1).fill(0);
  const ready = [];
  for (let s = 0; s <= last; s++) {
    for (let j = 0; j < m; j++) {
      if (board[s + j] === stamp[j]) matches[s]++;
    }
    if (matches[s] === m) ready.push(s);
  }
  const undone = [];
  for (let head = 0; head < ready.length; head++) {
    const s = ready[head];
    let blank = true;
    for (let p = s; p < s + m; p++) {
      if (board[p] !== "?") blank = false;
    }
    if (blank) continue;
    undone.push(s);
    for (let p = s; p < s + m; p++) {
      const letter = board[p];
      if (letter === "?") continue;
      board[p] = "?";
      for (let t = Math.max(0, p - m + 1); t <= Math.min(p, last); t++) {
        if (letter !== stamp[p - t] && ++matches[t] === m) ready.push(t);
      }
    }
  }
  if (board.some((c) => c !== "?")) return [];
  return undone.reverse();
}

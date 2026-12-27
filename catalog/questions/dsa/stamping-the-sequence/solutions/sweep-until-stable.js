function movesToStamp(stamp, target) {
  const m = stamp.length, n = target.length;
  const starts = n - m + 1; // how many places the stamp can go
  const undone = [];
  const board = target.split("");
  let changed = true;
  while (changed) {
    changed = false;
    for (let s = 0; s < starts; s++) {
      const window = board.slice(s, s + m);
      // A question mark fits any letter of the stamp.
      const fits = window.every((c, j) => c === "?" || c === stamp[j]);
      if (fits && window.some((c) => c !== "?")) {
        undone.push(s);
        board.fill("?", s, s + m);
        changed = true;
      }
    }
  }
  if (board.some((c) => c !== "?")) return [];
  return undone.reverse();
}

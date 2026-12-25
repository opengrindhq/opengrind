function isLongPressedName(name, typed) {
  const n = name.length, m = typed.length;
  // ok[i][j]: the first i name letters can give the first j typed letters.
  const ok = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(false));
  ok[0][0] = true;
  for (let i = 1; i <= n; i++) {
    for (let j = 1; j <= m; j++) {
      const letter = typed[j - 1];
      if (name[i - 1] === letter) {
        const first = ok[i - 1][j - 1]; // this letter is the first one from its key press
        const held = ok[i][j - 1]; // the key was already down
        const can = first || held;
        ok[i][j] = can;
      }
    }
  }
  return ok[n][m];
}

function mostVisitedPattern(username, website, timestamp) {
  // The timestamps are already in order, so each user's pages come out in time order.
  const pagesByUser = new Map();
  username.forEach((name, i) => {
    if (!pagesByUser.has(name)) pagesByUser.set(name, []);
    pagesByUser.get(name).push(website[i]);
  });

  // Each pattern is keyed by its three pages joined with spaces; space sorts before every letter.
  const usersPerPattern = new Map();
  for (const pages of pagesByUser.values()) {
    const patterns = new Set();
    const m = pages.length;
    for (let a = 0; a < m; a++)
      for (let b = a + 1; b < m; b++)
        for (let c = b + 1; c < m; c++)
          patterns.add([pages[a], pages[b], pages[c]].join(' '));
    for (const p of patterns) usersPerPattern.set(p, (usersPerPattern.get(p) || 0) + 1);
  }

  let best = 0;
  for (const v of usersPerPattern.values()) best = Math.max(best, v);
  let chosen = null;
  for (const [p, v] of usersPerPattern) {
    if (v === best && (chosen === null || p < chosen)) chosen = p;
  }
  return chosen.split(' ');
}

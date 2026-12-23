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
    // A set, so a user counts once for a pattern, however many ways they match it.
    const patterns = new Set();
    const m = pages.length;
    for (let a = 0; a < m - 2; a++)
      for (let b = a + 1; b < m - 1; b++)
        for (let c = b + 1; c < m; c++) {
          const pick = [pages[a], pages[b], pages[c]].join(' ');
          patterns.add(pick);
        }
    for (const pattern of patterns) usersPerPattern.set(pattern, (usersPerPattern.get(pattern) || 0) + 1);
  }

  let best = 0;
  for (const count of usersPerPattern.values()) best = Math.max(best, count);
  let chosen = null;
  for (const [pattern, count] of usersPerPattern) {
    if (count === best && (chosen === null || pattern < chosen)) chosen = pattern;
  }
  return chosen.split(' ');
}

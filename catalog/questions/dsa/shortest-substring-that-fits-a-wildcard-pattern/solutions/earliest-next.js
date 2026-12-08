function shortestMatchingSubstring(s, p) {
  const firstStar = p.indexOf("*");
  const secondStar = p.indexOf("*", firstStar + 1);
  const first = p.slice(0, firstStar);
  const middle = p.slice(firstStar + 1, secondStar);
  const last = p.slice(secondStar + 1);
  const n = s.length;
  const NONE = Infinity;

  // hits[q] is true when the pattern starts at position q of the text.
  const occurrences = (text, pattern) => {
    const m = pattern.length;
    const hits = new Array(n + 2).fill(false);
    if (m === 0) {
      for (let q = 0; q <= n; q++) hits[q] = true;
      return hits;
    }
    const fail = new Array(m).fill(0);
    let k = 0;
    for (let q = 1; q < m; q++) {
      while (k > 0 && pattern[q] !== pattern[k]) k = fail[k - 1];
      if (pattern[q] === pattern[k]) k++;
      fail[q] = k;
    }
    k = 0;
    for (let q = 0; q < text.length; q++) {
      while (k > 0 && text[q] !== pattern[k]) k = fail[k - 1];
      if (text[q] === pattern[k]) k++;
      if (k === m) {
        hits[q - m + 1] = true;
        k = fail[k - 1];
      }
    }
    return hits;
  };

  // nxt[q] is the first start at or after q, or Infinity when there is none.
  const nextTable = (hits) => {
    const nxt = new Array(n + 2).fill(NONE);
    for (let q = n; q >= 0; q--) nxt[q] = hits[q] ? q : nxt[q + 1];
    return nxt;
  };

  const starts = occurrences(s, first);
  const nextMiddle = nextTable(occurrences(s, middle));
  const nextLast = nextTable(occurrences(s, last));

  let best = NONE;
  for (let i = 0; i <= n; i++) {
    if (!starts[i]) continue;
    const j = nextMiddle[i + first.length];
    if (j === NONE) continue;
    const k = nextLast[j + middle.length];
    if (k === NONE) continue;
    best = Math.min(best, k + last.length - i);
  }
  return best === NONE ? -1 : best;
}

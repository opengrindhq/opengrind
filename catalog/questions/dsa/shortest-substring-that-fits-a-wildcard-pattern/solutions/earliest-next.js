function shortestMatchingSubstring(s, p) {
  const NONE = Infinity;
  const [first, middle, last] = p.split("*");
  const n = s.length;
  const firsts = occurrences(s, first);
  const middles = occurrences(s, middle);
  const lasts = occurrences(s, last);

  // nextMiddle[q] is the earliest copy of middle that begins at q or later.
  // nextLast is the same for last.
  const nextMiddle = new Array(n + 2).fill(NONE);
  const nextLast = new Array(n + 2).fill(NONE);
  for (let q = n; q >= 0; q--) {
    nextMiddle[q] = middles[q] ? q : nextMiddle[q + 1];
    nextLast[q] = lasts[q] ? q : nextLast[q + 1];
  }

  let best = NONE;
  for (let i = 0; i <= n; i++) {
    if (!firsts[i]) continue;
    const afterFirst = i + first.length;
    const j = nextMiddle[afterFirst];
    if (j === NONE) continue;
    const afterMiddle = j + middle.length;
    const k = nextLast[afterMiddle];
    if (k === NONE) continue;
    const length = k + last.length - i;
    best = Math.min(best, length);
  }
  return best === NONE ? -1 : best;
}

// hits[q] is true when a copy of piece begins at place q of text.
function occurrences(text, piece) {
  const n = text.length;
  const m = piece.length;
  const hits = new Array(n + 2).fill(false);
  if (m === 0) {
    // An empty piece fits at every place, the end of the text included.
    hits.fill(true, 0, n + 1);
    return hits;
  }

  // fail[t]: how many of the last letters of piece[0..t] also begin the piece, but not all t + 1.
  const fail = new Array(m).fill(0);
  let front = 0;
  for (let t = 1; t < m; t++) {
    while (front > 0 && piece[t] !== piece[front]) front = fail[front - 1];
    if (piece[t] === piece[front]) front++;
    fail[t] = front;
  }

  let kept = 0;
  for (let place = 0; place < n; place++) {
    const before = kept;
    let matched = before;
    while (matched > 0 && text[place] !== piece[matched]) matched = fail[matched - 1];
    if (text[place] === piece[matched]) matched++;
    // The next copy may begin inside a full one, so keep the letters that can belong to both.
    kept = matched === m ? fail[m - 1] : matched;
    const start = place - matched + 1;
    if (matched === m) hits[start] = true;
  }
  return hits;
}

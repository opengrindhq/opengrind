function isSubsequence(s, t) {
  let rest = t;
  for (const c of s) {
    const k = rest.indexOf(c);
    if (k === -1) return false;
    // Cut just after the match: the next letter of s must come later.
    rest = rest.slice(k + 1);
  }
  return true;
}

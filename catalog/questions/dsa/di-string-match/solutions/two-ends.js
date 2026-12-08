function diStringMatch(s) {
  let lo = 0, hi = s.length;
  const perm = [];
  for (const ch of s) {
    if (ch === "I") perm.push(lo++);
    else perm.push(hi--);
  }
  perm.push(lo);
  return perm;
}

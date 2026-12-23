function isSubsequence(s, t) {
  // i: how many letters of s are found, so s[i] is the letter needed next.
  let i = 0;
  for (let j = 0; j < t.length; j++) {
    const c = t[j];
    if (i < s.length && s[i] === c) i++;
  }
  return i === s.length;
}

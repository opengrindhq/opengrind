function checkStrings(s1, s2) {
  const letters = s2.split("");
  for (let i = 0; i < s1.length; i++) {
    const wanted = s1[i];
    let found = i;
    while (found < letters.length && letters[found] !== wanted) found += 2;
    if (found >= letters.length) return false;
    [letters[i], letters[found]] = [letters[found], letters[i]];
  }
  return true;
}

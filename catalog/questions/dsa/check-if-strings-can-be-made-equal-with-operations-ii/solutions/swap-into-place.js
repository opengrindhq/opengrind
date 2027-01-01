function checkStrings(s1, s2) {
  const letters = s2.split("");
  for (let i = 0; i < s1.length; i++) {
    const wanted = s1[i];
    let look = i;
    while (look < letters.length && letters[look] !== wanted) look += 2;
    if (look >= letters.length) return false;
    [letters[i], letters[look]] = [letters[look], letters[i]];
  }
  return true;
}

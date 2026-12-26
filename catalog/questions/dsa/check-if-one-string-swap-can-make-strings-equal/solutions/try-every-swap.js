function areAlmostEqual(s1, s2) {
  if (s1 === s2) return true;
  const n = s1.length;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      const letters = s1.split("");
      [letters[i], letters[j]] = [letters[j], letters[i]];
      if (letters.join("") === s2) return true;
    }
  }
  return false;
}

function areSentencesSimilar(sentence1, sentence2, similarPairs) {
  if (sentence1.length !== sentence2.length) return false;
  // Words hold only letters, so a space joins two of them safely.
  const similar = new Set();
  for (const [x, y] of similarPairs) {
    similar.add(x + " " + y);
    similar.add(y + " " + x);
  }
  for (let i = 0; i < sentence1.length; i++) {
    const a = sentence1[i];
    const b = sentence2[i];
    const pair = a + " " + b;
    if (a !== b && !similar.has(pair)) return false;
  }
  return true;
}

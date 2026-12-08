function minDistance(word1, word2) {
  if (word1.length < word2.length) [word1, word2] = [word2, word1];
  const m = word2.length;
  let previous = Array.from({ length: m + 1 }, (_, j) => j);
  for (let i = 1; i <= word1.length; i++) {
    const current = new Array(m + 1);
    current[0] = i;
    for (let j = 1; j <= m; j++) {
      if (word1[i - 1] === word2[j - 1]) {
        current[j] = previous[j - 1];
      } else {
        current[j] = 1 + Math.min(previous[j - 1], previous[j], current[j - 1]);
      }
    }
    previous = current;
  }
  return previous[m];
}

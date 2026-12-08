function arrayStringsAreEqual(word1, word2) {
  let i = 0, j = 0, a = 0, b = 0;
  while (i < word1.length && j < word2.length) {
    if (word1[i][a] !== word2[j][b]) return false;
    if (++a === word1[i].length) { i++; a = 0; }
    if (++b === word2[j].length) { j++; b = 0; }
  }
  return i === word1.length && j === word2.length;
}

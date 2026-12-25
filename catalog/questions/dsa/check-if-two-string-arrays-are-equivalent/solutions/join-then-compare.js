function arrayStringsAreEqual(word1, word2) {
  let text1 = "", text2 = "";
  for (const piece of word1) text1 += piece;
  for (const piece of word2) text2 += piece;
  const same = text1 === text2;
  return same;
}

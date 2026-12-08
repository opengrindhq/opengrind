function closeStrings(word1, word2) {
  const count1 = new Array(26).fill(0);
  const count2 = new Array(26).fill(0);
  for (const ch of word1) count1[ch.charCodeAt(0) - 97]++;
  for (const ch of word2) count2[ch.charCodeAt(0) - 97]++;
  for (let i = 0; i < 26; i++) {
    if ((count1[i] === 0) !== (count2[i] === 0)) return false;
  }
  count1.sort((a, b) => a - b);
  count2.sort((a, b) => a - b);
  return count1.every((value, i) => value === count2[i]);
}

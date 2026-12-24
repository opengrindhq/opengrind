function countLetters(word) {
  const count = new Array(26).fill(0); // one slot for each letter, a to z
  for (const letter of word) count[letter.charCodeAt(0) - 97]++;
  return count;
}

function closeStrings(word1, word2) {
  const count1 = countLetters(word1);
  const count2 = countLetters(word2);
  const sameLetters = count1.every((value, i) => (value === 0) === (count2[i] === 0));
  if (!sameLetters) return false; // no move brings in a letter the word doesn't have
  // An exchange trades counts between letters, so which letter owns a count doesn't matter.
  const sorted1 = [...count1].sort((a, b) => a - b);
  const sorted2 = [...count2].sort((a, b) => a - b);
  const sameCounts = sorted1.every((value, i) => value === sorted2[i]);
  return sameCounts;
}

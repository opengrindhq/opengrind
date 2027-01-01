/**
 * @param {string} word
 * @return {number}
 */
function countVowelSubstrings(word) {
  const vowels = "aeiou";
  let total = 0;
  let runStart = 0;
  let lastSeen = [-1, -1, -1, -1, -1];
  for (let end = 0; end < word.length; end++) {
    const v = vowels.indexOf(word[end]);
    if (v < 0) {
      runStart = end + 1;
      lastSeen = [-1, -1, -1, -1, -1];
      continue;
    }
    lastSeen[v] = end;
    const earliest = Math.min(...lastSeen);
    if (earliest >= 0) {
      const starts = earliest - runStart + 1;
      total += starts;
    }
  }
  return total;
}

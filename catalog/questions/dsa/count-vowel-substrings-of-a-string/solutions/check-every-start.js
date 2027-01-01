/**
 * @param {string} word
 * @return {number}
 */
function countVowelSubstrings(word) {
  const vowels = "aeiou";
  let total = 0;
  const n = word.length;
  for (let start = 0; start < n; start++) {
    const seen = new Set();
    let found = 0;
    let end = start;
    while (end < n && vowels.includes(word[end])) {
      seen.add(word[end]);
      if (seen.size === 5) {
        found++;
      }
      end++;
    }
    total += found;
  }
  return total;
}

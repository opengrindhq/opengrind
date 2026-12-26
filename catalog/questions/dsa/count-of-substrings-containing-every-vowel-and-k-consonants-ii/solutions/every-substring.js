/**
 * @param {string} word
 * @param {number} k
 * @return {number}
 */
function countOfSubstrings(word, k) {
  const vowels = "aeiou";
  let total = 0;
  for (let start = 0; start < word.length; start++) {
    const seen = new Set();
    let consonants = 0;
    let found = 0;  // substrings from this start that count
    for (let end = start; end < word.length; end++) {
      const letter = word[end];
      if (vowels.includes(letter)) seen.add(letter);
      else consonants++;
      if (consonants > k) break;
      if (consonants === k && seen.size === 5) found++;
    }
    total += found;
  }
  return total;
}

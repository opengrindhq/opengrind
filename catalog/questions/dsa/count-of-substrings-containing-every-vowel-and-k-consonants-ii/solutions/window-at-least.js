/**
 * @param {string} word
 * @param {number} k
 * @return {number}
 */
function countOfSubstrings(word, k) {
  const vowels = "aeiou";

  // Substrings with all five vowels and at least `need` consonants.
  const atLeast = (need) => {
    const counts = [0, 0, 0, 0, 0];
    let missing = 5, consonants = 0, left = 0, total = 0;
    for (let right = 0; right < word.length; right++) {
      const v = vowels.indexOf(word[right]);
      if (v >= 0) {
        if (counts[v]++ === 0) missing--;
      } else {
        consonants++;
      }
      while (missing === 0 && consonants >= need) {
        const gone = vowels.indexOf(word[left]);
        left++;
        if (gone >= 0) {
          if (--counts[gone] === 0) missing++;
        } else {
          consonants--;
        }
      }
      total += left;  // every start before `left` works for this end
    }
    return total;
  };

  const atLeastK = atLeast(k);
  const more = atLeast(k + 1);
  return atLeastK - more;
}

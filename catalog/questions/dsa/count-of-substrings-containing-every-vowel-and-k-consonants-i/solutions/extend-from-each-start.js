/**
 * @param {string} word
 * @param {number} k
 * @return {number}
 */
function countOfSubstrings(word, k) {
    const vowels = "aeiou";
    let total = 0;
    for (let start = 0; start < word.length; start++) {
        let mask = 0;
        let consonants = 0;
        let found = 0;
        for (let end = start; end < word.length; end++) {
            const p = vowels.indexOf(word[end]);
            if (p >= 0) {
                mask |= 1 << p;
            } else {
                consonants++;
                if (consonants > k) {
                    break; // every longer substring holds these consonants too
                }
            }
            if (consonants === k && mask === 31) {
                found++;
            }
        }
        total += found;
    }
    return total;
}

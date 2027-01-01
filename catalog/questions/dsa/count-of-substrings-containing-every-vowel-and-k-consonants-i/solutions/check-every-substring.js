/**
 * @param {string} word
 * @param {number} k
 * @return {number}
 */
function countOfSubstrings(word, k) {
    const vowels = "aeiou";
    let total = 0;
    for (let start = 0; start < word.length; start++) {
        let found = 0;
        for (let end = start; end < word.length; end++) {
            // Read this substring from its first letter.
            let mask = 0;
            let consonants = 0;
            for (let i = start; i <= end; i++) {
                const p = vowels.indexOf(word[i]);
                if (p >= 0) {
                    mask |= 1 << p;
                } else {
                    consonants++;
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

/**
 * @param {string} word
 * @return {number}
 */
function countVowels(word) {
    const n = word.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        const letter = word[i];
        if ("aeiou".includes(letter)) {
            const starts = i + 1; // a substring holding this vowel starts at 0..i
            const ends = n - i;   // and ends at i..n-1
            const share = starts * ends;
            total += share;
        }
    }
    return total;
}

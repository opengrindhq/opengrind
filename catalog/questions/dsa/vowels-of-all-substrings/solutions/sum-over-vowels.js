/**
 * @param {string} word
 * @return {number}
 */
function countVowels(word) {
    const n = word.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        if ("aeiou".includes(word[i])) {
            total += (i + 1) * (n - i);
        }
    }
    return total;
}

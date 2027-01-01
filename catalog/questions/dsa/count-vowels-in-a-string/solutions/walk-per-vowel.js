/**
 * @param {string} s
 * @return {number}
 */
function countVowels(s) {
    const vowels = "aeiouAEIOU";
    let count = 0;
    for (const vowel of vowels) {
        for (const ch of s) {
            if (ch === vowel) count++;
        }
    }
    return count;
}

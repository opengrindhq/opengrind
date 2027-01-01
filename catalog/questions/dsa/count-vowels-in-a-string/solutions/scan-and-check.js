/**
 * @param {string} s
 * @return {number}
 */
function countVowels(s) {
    const vowels = "aeiouAEIOU";
    let count = 0;
    for (const ch of s) {
        if (vowels.includes(ch)) count++;
    }
    return count;
}

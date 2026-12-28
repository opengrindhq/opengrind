/**
 * @param {string} word
 * @return {number}
 */
function countVowels(word) {
    let total = 0;
    for (let start = 0; start < word.length; start++) {
        let vowels = 0; // vowels in word[start..end]
        for (let end = start; end < word.length; end++) {
            if ("aeiou".includes(word[end])) {
                vowels++;
            }
            total += vowels;
        }
    }
    return total;
}

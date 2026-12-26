/**
 * @param {string[]} words
 * @param {number} left
 * @param {number} right
 * @return {number}
 */
function vowelStrings(words, left, right) {
    const vowels = "aeiou";
    let count = 0;
    for (let i = left; i <= right; i++) {
        const word = words[i];
        // A one-letter word gives the same letter twice.
        const first = word[0];
        const last = word[word.length - 1];
        if (vowels.includes(first) && vowels.includes(last)) {
            count++;
        }
    }
    return count;
}

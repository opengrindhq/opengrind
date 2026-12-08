/**
 * @param {string} word
 * @return {number}
 */
function removeAlmostEqualCharacters(word) {
    let count = 0;
    let i = 1;
    while (i < word.length) {
        if (Math.abs(word.charCodeAt(i) - word.charCodeAt(i - 1)) <= 1) {
            // Change this letter to one that clashes with neither neighbor, then skip the letter after it.
            count++;
            i += 2;
        } else {
            i++;
        }
    }
    return count;
}

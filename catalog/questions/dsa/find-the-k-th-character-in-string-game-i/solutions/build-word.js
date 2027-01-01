/**
 * @param {number} k
 * @return {string}
 */
function kthCharacter(k) {
    let word = "a";
    while (word.length < k) {
        const size = word.length;
        for (let i = 0; i < size; i++) {
            const shift = (word.charCodeAt(i) - 97 + 1) % 26;  // z wraps around to a
            word += String.fromCharCode(97 + shift);
        }
    }
    return word[k - 1];
}

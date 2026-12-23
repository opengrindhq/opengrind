/**
 * @param {string[]} letters
 * @param {string} target
 * @return {string}
 */
function nextGreatestLetter(letters, target) {
    for (let i = 0; i < letters.length; i++) {
        const letter = letters[i];
        if (letter > target) return letter;
    }
    return letters[0];
}

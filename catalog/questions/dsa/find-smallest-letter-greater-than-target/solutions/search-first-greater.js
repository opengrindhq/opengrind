/**
 * @param {string[]} letters
 * @param {string} target
 * @return {string}
 */
function nextGreatestLetter(letters, target) {
    let low = 0, high = letters.length;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const letter = letters[mid];
        if (letter <= target) {
            low = mid + 1;
        } else {
            high = mid;
        }
    }
    // When low runs off the end, no letter is greater than the target, so wrap to the first one.
    return letters[low % letters.length];
}

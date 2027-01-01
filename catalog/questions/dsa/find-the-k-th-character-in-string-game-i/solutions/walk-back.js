/**
 * @param {number} k
 * @return {string}
 */
function kthCharacter(k) {
    let index = k - 1;  // count places from 0
    let size = 1;
    while (size < k) size *= 2;  // the length of the finished word
    let shifts = 0;
    while (size > 1) {
        const half = size / 2;  // the last operation still in play copied this many letters
        if (index >= half) {
            index -= half;  // go back to the letter this one was copied from
            shifts++;
        }
        size = half;  // undo that operation
    }
    return String.fromCharCode(97 + (shifts % 26));
}

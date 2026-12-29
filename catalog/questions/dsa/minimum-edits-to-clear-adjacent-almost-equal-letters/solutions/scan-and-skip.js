/**
 * @param {string} word
 * @return {number}
 */
function removeAlmostEqualCharacters(word) {
    let count = 0;
    let i = 1;
    while (i < word.length) {
        const left = word.charCodeAt(i - 1), right = word.charCodeAt(i);
        const gap = Math.abs(right - left);
        if (gap <= 1) {
            // Change the right letter to one that clashes with neither neighbor. That settles the pair
            // after it too, so the next pair to check starts at the untouched letter beyond.
            count++;
            i += 2;
        } else {
            i++;
        }
    }
    return count;
}

/**
 * @param {string} s
 * @return {number}
 */
function appealSum(s) {
    const lastSeen = new Array(26).fill(-1);
    let endingHere = 0, total = 0;
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 97;
        // Substrings that start after the last copy of this letter gain it as a new distinct letter.
        endingHere += i - lastSeen[c];
        lastSeen[c] = i;
        total += endingHere;
    }
    return total;
}

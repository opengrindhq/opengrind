/**
 * @param {string} s
 * @return {number}
 */
function appealSum(s) {
    const lastSeen = new Array(26).fill(-1);
    let endingHere = 0, total = 0;
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 97;
        const last = lastSeen[c];
        // Only the substrings that start after the last copy gain a new letter.
        const gained = i - last;
        endingHere += gained;
        lastSeen[c] = i;
        total += endingHere;
    }
    return total;
}

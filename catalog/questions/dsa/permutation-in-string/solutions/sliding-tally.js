/**
 * @param {string} s1
 * @param {string} s2
 * @return {boolean}
 */
function checkInclusion(s1, s2) {
    const size = s1.length, n = s2.length;
    if (size > n) return false;
    const need = new Array(26).fill(0); // how many of each letter s1 has
    const have = new Array(26).fill(0); // how many of each letter the block has
    for (const ch of s1) need[ch.charCodeAt(0) - 97]++;
    for (let end = 0; end < n; end++) {
        const start = Math.max(0, end - size + 1);
        const length = end - start + 1; // shorter than size until the first block is full
        const entering = s2.charCodeAt(end) - 97;
        have[entering]++;
        if (end >= size) {
            const leaving = s2.charCodeAt(end - size) - 97;
            have[leaving]--;
        }
        if (length === size && have.every((count, letter) => count === need[letter])) return true;
    }
    return false;
}

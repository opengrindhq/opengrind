/**
 * @param {string} s
 * @return {number[]}
 */
function letterFrequencies(s) {
    const counts = new Array(26).fill(0);
    for (let i = 0; i < 26; i++) {
        const letter = String.fromCharCode(97 + i);
        // Read the whole string for this one letter.
        for (const ch of s) {
            if (ch === letter) counts[i]++;
        }
    }
    return counts;
}

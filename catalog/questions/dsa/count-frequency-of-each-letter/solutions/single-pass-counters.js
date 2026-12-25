/**
 * @param {string} s
 * @return {number[]}
 */
function letterFrequencies(s) {
    const counts = new Array(26).fill(0);
    for (let i = 0; i < s.length; i++) {
        const slot = s.charCodeAt(i) - 97;
        counts[slot]++;
    }
    return counts;
}

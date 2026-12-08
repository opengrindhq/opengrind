/**
 * @param {string} s
 * @return {number}
 */
function minDeletions(s) {
    const freq = new Array(26).fill(0);
    for (const c of s) {
        freq[c.charCodeAt(0) - 97]++;
    }
    freq.sort((a, b) => b - a);
    const taken = new Set();
    let deletions = 0;
    for (let count of freq) {
        while (count > 0 && taken.has(count)) {
            count--;
            deletions++;
        }
        if (count > 0) {
            taken.add(count);
        }
    }
    return deletions;
}

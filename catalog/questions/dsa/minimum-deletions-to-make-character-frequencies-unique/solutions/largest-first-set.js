/**
 * @param {string} s
 * @return {number}
 */
function minDeletions(s) {
    const counts = new Array(26).fill(0);
    for (const c of s) {
        counts[c.charCodeAt(0) - 97]++;
    }
    counts.sort((a, b) => b - a);
    const taken = new Set();
    let deletions = 0;
    for (const before of counts) {
        let count = before;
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

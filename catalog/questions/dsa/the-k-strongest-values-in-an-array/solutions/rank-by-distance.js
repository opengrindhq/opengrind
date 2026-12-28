/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function getStrongest(arr, k) {
    const ordered = [...arr].sort((a, b) => a - b);
    const middle = Math.floor((ordered.length - 1) / 2);
    const centre = ordered[middle];
    const measured = [];
    for (const value of ordered) {
        const distance = Math.abs(value - centre);
        measured.push([distance, value]);
    }
    // Farthest first, and on a tie the bigger value first.
    const ranked = [...measured].sort((a, b) => b[0] - a[0] || b[1] - a[1]);
    const picked = ranked.slice(0, k).map((pair) => pair[1]);
    return picked;
}

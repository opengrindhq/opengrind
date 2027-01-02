/**
 * @param {string} s
 * @return {number}
 */
function maxDiff(s) {
    const n = s.length;
    const first = s[0] === '0' ? 1 : -1;
    let current = first;  // the best score of a substring that ends at place i
    let best = first;
    for (let i = 1; i < n; i++) {
        const worth = s[i] === '0' ? 1 : -1;
        // A substring that ends here either extends the best one before it or starts fresh at this character.
        const extended = current + worth;
        current = Math.max(worth, extended);
        best = Math.max(best, current);
    }
    return best;
}

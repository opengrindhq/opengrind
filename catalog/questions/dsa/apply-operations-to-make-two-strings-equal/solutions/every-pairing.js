/**
 * @param {string} s1
 * @param {string} s2
 * @param {number} x
 * @return {number}
 */
function minOperations(s1, s2, x) {
    const diffs = [];
    for (let i = 0; i < s1.length; i++) {
        if (s1[i] !== s2[i]) diffs.push(i);
    }
    if (diffs.length % 2 === 1) return -1;

    // The least cost that clears every difference in `rest`.
    function cheapest(rest) {
        if (rest.length === 0) return 0;
        const first = rest[0];
        let best = -1;
        for (let i = 1; i < rest.length; i++) {
            const partner = rest[i];
            const cost = Math.min(x, partner - first);
            const others = rest.filter((_, j) => j !== 0 && j !== i);
            const after = cheapest(others);
            const total = cost + after;
            if (best === -1 || total < best) best = total;
        }
        return best;
    }

    return cheapest(diffs);
}

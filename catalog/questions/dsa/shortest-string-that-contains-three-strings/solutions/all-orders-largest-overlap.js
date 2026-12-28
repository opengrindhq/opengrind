// Joins two strings, reusing as much of the left one as the right one can share.
function joinStrings(left, right) {
    if (left.includes(right)) return left;
    for (let k = Math.min(left.length, right.length); k > 0; k--) {
        if (left.endsWith(right.slice(0, k))) return left + right.slice(k);
    }
    return left + right;
}

/**
 * @param {string} a
 * @param {string} b
 * @param {string} c
 * @return {string}
 */
function minimumString(a, b, c) {
    const orders = [[a, b, c], [a, c, b], [b, a, c], [b, c, a], [c, a, b], [c, b, a]];
    let best = null;
    for (const [x, y, z] of orders) {
        const pair = joinStrings(x, y);
        const candidate = joinStrings(pair, z);
        if (best === null || candidate.length < best.length ||
            (candidate.length === best.length && candidate < best)) {
            best = candidate;
        }
    }
    return best;
}

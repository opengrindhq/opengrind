/**
 * @param {string} ring
 * @param {string} key
 * @return {number}
 */
function findRotateSteps(ring, key) {
    const r = ring.length, m = key.length;
    const copies = new Map();
    for (let i = 0; i < r; i++) {
        if (!copies.has(ring[i])) copies.set(ring[i], []);
        copies.get(ring[i]).push(i);
    }
    // cost[p]: fewest steps to spell the rest of the word when dial position p is under the pointer.
    let cost = new Array(r).fill(0);
    for (let i = m - 1; i >= 0; i--) {
        const next = new Array(r);
        for (let p = 0; p < r; p++) {
            let best = Infinity;
            for (const q of copies.get(key[i])) {
                const d = Math.min(Math.abs(p - q), r - Math.abs(p - q));
                best = Math.min(best, d + 1 + cost[q]);
            }
            next[p] = best;
        }
        cost = next;
    }
    return cost[0];
}

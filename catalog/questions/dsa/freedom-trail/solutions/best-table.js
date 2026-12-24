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
        const letter = key[i];
        const row = new Array(r).fill(0);
        for (let p = 0; p < r; p++) {
            let best = Infinity;
            let land = -1;
            for (const q of copies.get(letter)) {
                const gap = Math.abs(p - q);
                const turns = Math.min(gap, r - gap); // the shorter way round
                const after = cost[q];
                const total = turns + 1 + after;
                if (total < best) {
                    best = total;
                    land = q; // the copy this cost lands on
                }
            }
            row[p] = best;
        }
        cost = row;
    }
    return cost[0];
}

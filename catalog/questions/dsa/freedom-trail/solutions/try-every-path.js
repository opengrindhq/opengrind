/**
 * @param {string} ring
 * @param {string} key
 * @return {number}
 */
function findRotateSteps(ring, key) {
    const r = ring.length;
    const copies = new Map();
    for (let i = 0; i < r; i++) {
        if (!copies.has(ring[i])) copies.set(ring[i], []);
        copies.get(ring[i]).push(i);
    }

    // Fewest steps to spell the word from letter i on when dial position at is under the pointer.
    function spell(i, at) {
        if (i === key.length) return 0;
        const letter = key[i];
        let best = Infinity;
        for (const to of copies.get(letter)) {
            const gap = Math.abs(at - to);
            const turns = Math.min(gap, r - gap); // the shorter way round
            const after = spell(i + 1, to);
            const total = turns + 1 + after;
            best = Math.min(best, total);
        }
        return best;
    }

    const fewest = spell(0, 0);
    return fewest;
}

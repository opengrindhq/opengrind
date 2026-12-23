/**
 * @param {number[]} stones
 * @return {number}
 */
function lastStoneWeight(stones) {
    const n = stones.length;
    let total = 0;
    for (const weight of stones) total += weight;
    let best = total;
    for (let mask = 0; mask < (1 << n); mask++) {
        // Bit i of the mask says whether stone i goes in this pile.
        let pile = 0;
        for (let i = 0; i < n; i++) {
            if (mask >> i & 1) pile += stones[i];
        }
        const other = total - pile;
        const gap = Math.abs(other - pile);
        best = Math.min(best, gap);
    }
    return best;
}

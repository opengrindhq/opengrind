/**
 * @param {number[]} nums
 * @param {number} low
 * @param {number} high
 * @return {number}
 */
function countPairs(nums, low, high) {
    // Pairs whose XOR is below `limit`. For each set bit b of the limit, count the pairs that match the limit
    // above b and have a 0 at b, by grouping the values after dropping their lowest b bits.
    const pairsBelow = (limit) => {
        let total = 0;
        for (let b = 0; b < 16; b++) {
            if (!((limit >> b) & 1)) continue;
            const want = (limit >> b) ^ 1;
            const counts = new Map();
            for (const v of nums) counts.set(v >> b, (counts.get(v >> b) || 0) + 1);
            if (want === 0) {
                for (const c of counts.values()) total += c * (c - 1) / 2;
            } else {
                let ordered = 0;
                for (const [key, c] of counts) ordered += c * (counts.get(key ^ want) || 0);
                total += ordered / 2;
            }
        }
        return total;
    };
    return pairsBelow(high + 1) - pairsBelow(low);
}

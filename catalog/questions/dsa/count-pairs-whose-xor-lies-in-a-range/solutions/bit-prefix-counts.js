/**
 * @param {number[]} nums
 * @param {number} low
 * @param {number} high
 * @return {number}
 */
function countPairs(nums, low, high) {
    // An XOR is below `limit` when, at the first digit where they differ, the limit has a 1 and the XOR a 0.
    // So for each 1 in the limit, count the XORs that match the limit before it and have a 0 there.
    const pairsBelow = (limit) => {
        let total = 0;
        for (let b = 15; b >= 0; b--) {  // every limit here is below 2^16
            const digit = (limit >> b) & 1;
            if (digit === 0) continue;
            const want = (limit >> b) ^ 1;  // the first digits such an XOR has
            const counts = new Map();  // how many numbers share each set of first digits
            for (const v of nums) counts.set(v >> b, (counts.get(v >> b) || 0) + 1);
            let found = 0;
            if (want === 0) {
                for (const c of counts.values()) found += c * (c - 1) / 2;
            } else {
                for (const [group, c] of counts) found += c * (counts.get(group ^ want) || 0);
                found /= 2;  // each pair was met from both sides
            }
            total += found;
        }
        return total;
    };
    const belowHigh = pairsBelow(high + 1);
    const belowLow = pairsBelow(low);
    return belowHigh - belowLow;
}

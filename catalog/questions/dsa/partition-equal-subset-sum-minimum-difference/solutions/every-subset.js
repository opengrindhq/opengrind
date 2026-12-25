/**
 * @param {number[]} arr
 * @return {number}
 */
function minSubsetDifference(arr) {
    const n = arr.length;
    let total = 0;
    for (const x of arr) total += x;
    let best = total;
    // Up to 100 elements need up to 100 bits, more than a number can shift, so the mask is a BigInt.
    const splits = 1n << BigInt(n);
    for (let mask = 0n; mask < splits; mask++) {
        // Bit i of the mask says whether element i goes in this group.
        let group = 0;
        for (let i = 0; i < n; i++) {
            if (mask >> BigInt(i) & 1n) group += arr[i];
        }
        const other = total - group;
        const gap = Math.abs(other - group);
        best = Math.min(best, gap);
    }
    return best;
}

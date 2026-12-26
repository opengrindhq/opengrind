/**
 * @param {number[]} piles
 * @param {number} k
 * @return {number}
 */
function minStoneSum(piles, k) {
    const sizes = piles.slice();
    for (let op = 0; op < k; op++) {
        let i = 0;
        for (let j = 1; j < sizes.length; j++) {
            if (sizes[j] > sizes[i]) i = j;  // the largest pile now, the first one on a tie
        }
        const size = sizes[i];
        const removed = Math.floor(size / 2);
        const kept = size - removed;  // an odd pile keeps the larger part
        sizes[i] = kept;
    }
    let total = 0;
    for (const size of sizes) total += size;
    return total;
}

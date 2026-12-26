/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number[][]} edges
 * @return {number}
 */
function maximumValueSum(nums, k, edges) {
    let best = 0;
    for (let chosen = 0; chosen < 2 ** edges.length; chosen++) {
        // Bit i of chosen says whether edge i is used.
        const used = edges.filter((_, i) => Math.floor(chosen / 2 ** i) % 2 === 1);
        const values = [...nums];
        for (const [u, v] of used) {
            values[u] ^= k;
            values[v] ^= k;
        }
        const total = values.reduce((sum, value) => sum + value, 0);
        best = Math.max(best, total);
    }
    return best;
}

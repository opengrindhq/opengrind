/**
 * @param {number[]} nums
 * @param {number[][]} requests
 * @return {number}
 */
function maxSumRangeQuery(nums, requests) {
    const MOD = 1000000007;
    const n = nums.length;
    const counts = new Array(n).fill(0); // how many requests cover each position
    for (const [start, end] of requests) {
        for (let position = start; position <= end; position++) {
            counts[position] += 1;
        }
    }
    const busiest = [...counts].sort((a, b) => b - a); // the same counts, largest first
    const values = [...nums].sort((a, b) => b - a);
    let total = 0;
    for (let i = 0; i < n; i++) {
        const value = values[i];
        const count = busiest[i];
        const product = value * count;
        total = (total + product) % MOD;
    }
    return total;
}

/**
 * @param {number[]} nums
 * @param {number[][]} requests
 * @return {number}
 */
function maxSumRangeQuery(nums, requests) {
    const MOD = 1000000007;
    const n = nums.length;
    // change[i] is how much the count differs from position i - 1 to position i. One extra box past the end.
    const change = new Array(n + 1).fill(0);
    for (const [start, end] of requests) {
        const past = end + 1; // the first position the request doesn't cover
        change[start] += 1;
        change[past] -= 1;
    }
    const counts = []; // how many requests cover each position
    let running = 0;
    for (let i = 0; i < n; i++) {
        running += change[i];
        counts.push(running);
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

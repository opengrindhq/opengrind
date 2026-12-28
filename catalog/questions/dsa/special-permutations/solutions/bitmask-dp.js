/**
 * @param {number[]} nums
 * @return {number}
 */
function specialPerm(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    const adjacent = nums.map((a, i) =>
        nums.map((b, j) => i !== j && (a % b === 0 || b % a === 0)));
    const full = (1 << n) - 1;
    // ways[mask][last]: orderings of the numbers in mask that end with number last.
    const ways = Array.from({ length: 1 << n }, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) ways[1 << i][i] = 1;
    for (let mask = 1; mask <= full; mask++) {
        for (let last = 0; last < n; last++) {
            const count = ways[mask][last];
            if (count === 0) continue;
            for (let nxt = 0; nxt < n; nxt++) {
                if (adjacent[last][nxt] && !(mask & (1 << nxt))) {
                    const row = ways[mask | (1 << nxt)];
                    row[nxt] = (row[nxt] + count) % MOD;
                }
            }
        }
    }
    let total = 0;
    for (const count of ways[full]) total = (total + count) % MOD;
    return total;
}

/**
 * @param {number} n
 * @return {number}
 */
function countPermutations(n) {
    const MOD = 1000000007n;
    const ways = new Array(n + 1).fill(0n);  // ways[k]: how many permutations of k items count
    ways[0] = 1n;                            // no items: one way, do nothing
    for (let i = 1; i <= n; i++) {
        const partners = BigInt(i - 1);           // where item i can move to
        const orders = partners * BigInt(i - 2);  // and then where that item can move to
        const less1 = ways[i - 1];
        const less2 = i >= 2 ? ways[i - 2] : 0n;
        const less3 = i >= 3 ? ways[i - 3] : 0n;
        const pairs = partners * less2;
        const threes = orders * less3;
        const total = (less1 + pairs + threes) % MOD;
        ways[i] = total;
    }
    return Number(ways[n]);
}

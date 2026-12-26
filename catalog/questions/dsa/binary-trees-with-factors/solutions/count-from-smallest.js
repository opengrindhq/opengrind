/**
 * @param {number[]} arr
 * @return {number}
 */
function numFactoredBinaryTrees(arr) {
    const MOD = 1000000007;
    const values = [...arr].sort((p, q) => p - q);
    const ways = new Map();
    let answer = 0;
    for (const x of values) {
        let total = 1;  // the tree that is just x
        for (const a of values) {
            if (a >= x) break;
            const b = x / a;
            const rest = x % a;
            if (rest === 0 && ways.has(b)) {
                // Products of two counts can pass 2^53, so multiply as BigInt.
                const leftWays = ways.get(a), rightWays = ways.get(b);
                const product = (BigInt(leftWays) * BigInt(rightWays)) % BigInt(MOD);
                total = (total + Number(product)) % MOD;
            }
        }
        ways.set(x, total);
        answer = (answer + total) % MOD;
    }
    return answer;
}

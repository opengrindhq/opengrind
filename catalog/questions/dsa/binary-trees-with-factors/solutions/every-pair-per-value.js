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
            for (const b of values) {
                if (a * b === x && ways.has(a) && ways.has(b)) {
                    // Products of two counts can pass 2^53, so multiply as BigInt.
                    const product = (BigInt(ways.get(a)) * BigInt(ways.get(b))) % BigInt(MOD);
                    total = (total + Number(product)) % MOD;
                }
            }
        }
        ways.set(x, total);
        answer = (answer + total) % MOD;
    }
    return answer;
}

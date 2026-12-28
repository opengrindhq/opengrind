/**
 * @param {number[]} resistance
 * @return {number[]}
 */
function sumSmallerEarlier(resistance) {
    const MOD = 1000000007;
    const values = [...new Set(resistance)].sort((a, b) => a - b);
    const size = values.length;
    const rankOf = new Map();
    values.forEach((v, k) => rankOf.set(v, k + 1));
    const tree = new Array(size + 1).fill(0); // tree[i]: the sum stored in block i; block 0 is not used
    const result = [];
    for (const x of resistance) {
        const rank = rankOf.get(x);
        let total = 0;
        for (let i = rank - 1; i > 0; i -= i & -i) total += tree[i];
        result.push(total % MOD);
        for (let i = rank; i <= size; i += i & -i) tree[i] = (tree[i] + x) % MOD;
    }
    return result;
}

/**
 * @param {number[]} resistance
 * @return {number[]}
 */
function sumSmallerEarlier(resistance) {
    const MOD = 1000000007;
    const values = [...new Set(resistance)].sort((a, b) => a - b);
    const m = values.length;
    const rankOf = new Map();
    values.forEach((v, i) => rankOf.set(v, i + 1));
    const tree = new Array(m + 1).fill(0);
    const result = [];
    for (const x of resistance) {
        const r = rankOf.get(x);
        let total = 0;
        for (let i = r - 1; i > 0; i -= i & -i) total += tree[i];
        result.push(total % MOD);
        for (let i = r; i <= m; i += i & -i) tree[i] = (tree[i] + x) % MOD;
    }
    return result;
}

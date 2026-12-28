const MOD_BIG = 1000000007n;

function mulMod(a, b) {
    return Number((BigInt(a) * BigInt(b)) % MOD_BIG);
}

function xorAfterQueries(nums, queries) {
    const vals = nums.slice();
    for (const [l, r, k, v] of queries) {
        let idx = l;
        while (idx <= r) {
            vals[idx] = mulMod(vals[idx], v);
            idx += k;
        }
    }
    let result = 0;
    for (const x of vals) result ^= x;
    return result;
}

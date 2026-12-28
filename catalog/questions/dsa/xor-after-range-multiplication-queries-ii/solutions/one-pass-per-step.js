const MOD = 1000000007;
const MOD_BIG = 1000000007n;

function mulMod(a, b) {
    return Number((BigInt(a) * BigInt(b)) % MOD_BIG);
}

function powMod(base, exp) {
    let result = 1n;
    let b = BigInt(base) % MOD_BIG;
    let e = BigInt(exp);
    while (e > 0n) {
        if (e & 1n) result = result * b % MOD_BIG;
        b = b * b % MOD_BIG;
        e >>= 1n;
    }
    return Number(result);
}

function xorAfterQueries(nums, queries) {
    const n = nums.length;
    const vals = nums.slice();
    const groups = new Map();
    for (const [l, r, k, v] of queries) {
        if (!groups.has(k)) groups.set(k, []);
        groups.get(k).push([l, r, v]);
    }
    for (const [k, group] of groups) {
        // change[i] is what the factor is multiplied by when a chain reaches index i.
        const change = new Array(n).fill(1);
        for (const [l, r, v] of group) {
            const last = l + Math.floor((r - l) / k) * k; // the last index this query multiplies
            const after = last + k;
            const undo = powMod(v, MOD - 2); // v * undo is 1 modulo MOD
            change[l] = mulMod(change[l], v);
            if (after < n) change[after] = mulMod(change[after], undo);
        }
        const factor = new Array(n).fill(1);
        for (let i = 0; i < n; i++) {
            const back = i - k;
            const carried = back >= 0 ? factor[back] : 1;
            factor[i] = mulMod(carried, change[i]);
            vals[i] = mulMod(vals[i], factor[i]);
        }
    }
    let result = 0;
    for (const x of vals) result ^= x;
    return result;
}

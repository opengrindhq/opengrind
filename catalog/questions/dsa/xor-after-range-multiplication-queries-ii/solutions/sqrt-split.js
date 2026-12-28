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
    const block = Math.floor(Math.sqrt(queries.length / 3)) + 1;
    const groups = new Map();
    for (const [l, r, k, v] of queries) {
        if (k >= block) {
            for (let idx = l; idx <= r; idx += k) {
                vals[idx] = mulMod(vals[idx], v);
            }
        } else {
            if (!groups.has(k)) groups.set(k, []);
            groups.get(k).push([l, r, v]);
        }
    }
    for (const [k, group] of groups) {
        const mult = new Array(n).fill(1);
        for (const [l, r, v] of group) {
            mult[l] = mulMod(mult[l], v);
            const last = l + Math.floor((r - l) / k) * k; // the last index this query multiplies
            const after = last + k;
            if (after < n) {
                const undo = powMod(v, MOD - 2); // v * undo is 1 modulo MOD
                mult[after] = mulMod(mult[after], undo);
            }
        }
        for (let i = k; i < n; i++) {
            mult[i] = mulMod(mult[i], mult[i - k]);
        }
        for (let i = 0; i < n; i++) {
            vals[i] = mulMod(vals[i], mult[i]);
        }
    }
    let result = 0;
    for (const x of vals) result ^= x;
    return result;
}

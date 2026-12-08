/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} limit
 * @return {number}
 */
function maxProduct(nums, k, limit) {
    const OFF = 1800;
    const OVER = limit + 1;
    const span = limit + 2;
    const key = (par, p) => par * span + p;
    const times = (p, v) => {
        if (v === 0 || p === 0) return 0;
        if (p === OVER || p * v > limit) return OVER;
        return p * v;
    };
    // key -> BigInt bitset of alternating sums (bit OFF + sum).
    const cur = new Map();
    for (const v of nums) {
        const start = v === 0 ? 0 : (v <= limit ? v : OVER);
        const ext = new Map();
        ext.set(key(1, start), 1n << BigInt(OFF + v));
        for (const [kk, bits] of cur) {
            const par = Math.floor(kk / span);
            const p = kk % span;
            const moved = par === 0 ? bits << BigInt(v) : bits >> BigInt(v);
            const nk = key(1 - par, times(p, v));
            ext.set(nk, (ext.get(nk) || 0n) | moved);
        }
        for (const [kk, bits] of ext) {
            cur.set(kk, (cur.get(kk) || 0n) | bits);
        }
    }
    const target = OFF + k;
    let best = -1;
    if (target >= 0 && target <= 2 * OFF) {
        for (const [kk, bits] of cur) {
            const p = kk % span;
            if (p !== OVER && ((bits >> BigInt(target)) & 1n) === 1n && p > best) best = p;
        }
    }
    return best;
}

/**
 * @param {number[]} strength
 * @return {number}
 */
function totalStrength(strength) {
    const MOD = 1000000007;
    const n = strength.length;
    // pre[k] is the sum of the first k strengths; pp[k] is the sum of pre[0] through pre[k - 1].
    const pre = new Array(n + 1).fill(0);
    const pp = new Array(n + 2).fill(0);
    for (let k = 0; k < n; k++) pre[k + 1] = (pre[k] + strength[k]) % MOD;
    for (let k = 0; k <= n; k++) pp[k + 1] = (pp[k] + pre[k]) % MOD;

    // left: nearest strictly weaker wizard on the left, or -1. right: nearest weaker or equal one on the right, or n.
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(n);
    const open = [];
    for (let i = 0; i < n; i++) {
        while (open.length > 0 && strength[open[open.length - 1]] >= strength[i]) {
            right[open.pop()] = i;
        }
        left[i] = open.length > 0 ? open[open.length - 1] : -1;
        open.push(i);
    }

    // The products can pass 2^53, so the running total and each weighted term use BigInt.
    const bigMod = BigInt(MOD);
    let total = 0n;
    for (let i = 0; i < n; i++) {
        const l = left[i], r = right[i];
        const countLeft = i - l, countRight = r - i;
        const ends = ((pp[r + 1] - pp[i + 1]) % MOD + MOD) % MOD;
        const starts = ((pp[i + 1] - pp[l + 1]) % MOD + MOD) % MOD;
        const spread = ((countLeft * ends - countRight * starts) % MOD + MOD) % MOD;
        total = (total + BigInt(strength[i]) * BigInt(spread)) % bigMod;
    }
    return Number(total);
}

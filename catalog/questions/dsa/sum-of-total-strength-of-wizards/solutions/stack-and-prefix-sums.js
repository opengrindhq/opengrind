/**
 * @param {number[]} strength
 * @return {number}
 */
function totalStrength(strength) {
    const MOD = 1000000007;
    const n = strength.length;
    // pre[k] is the sum of the first k strengths. pp[k] is the sum of pre[0] through pre[k - 1].
    const pre = new Array(n + 1).fill(0);
    const pp = new Array(n + 2).fill(0);
    for (let k = 0; k < n; k++) pre[k + 1] = (pre[k] + strength[k]) % MOD;
    for (let j = 0; j <= n; j++) pp[j + 1] = (pp[j] + pre[j]) % MOD;

    // left[i]: the nearest strictly weaker wizard on the left, or -1.
    // right[i]: the nearest weaker or equal wizard on the right, or n. Ties stop one side only,
    // so a run with two equal weakest wizards belongs to the rightmost of them.
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(n);
    const stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length > 0 && strength[stack[stack.length - 1]] >= strength[i]) {
            const closed = stack.pop();
            right[closed] = i;
        }
        left[i] = stack.length > 0 ? stack[stack.length - 1] : -1;
        stack.push(i);
    }

    // strength[w] * blockSum can pass 2^53, so that product and the total use BigInt.
    let total = 0n;
    for (let w = 0; w < n; w++) {
        const before = left[w], after = right[w];
        const starts = w - before;
        const ends = after - w;
        // A run from a to b has the sum pre[b + 1] - pre[a]. Wizard w owns every run with
        // before < a <= w <= b < after, so each end counts once per start, and each start once per end.
        // Adding MOD keeps a difference of two remainders from going below zero.
        const endSum = (pp[after + 1] - pp[w + 1] + MOD) % MOD;
        const startSum = (pp[w + 1] - pp[before + 1] + MOD) % MOD;
        const blockSum = ((starts * endSum - ends * startSum) % MOD + MOD) % MOD;
        const added = BigInt(strength[w]) * BigInt(blockSum) % BigInt(MOD);
        total = (total + added) % BigInt(MOD);
    }
    return Number(total);
}

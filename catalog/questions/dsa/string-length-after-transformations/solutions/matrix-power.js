function lengthAfterTransformations(s, t, nums) {
    // BigInt keeps products of two residues exact.
    const MOD = 1000000007n;
    const zero = () => new Array(26).fill(0n);
    // step[c][d]: how many letters d one letter c turns into in a single transformation.
    let power = [];
    for (let c = 0; c < 26; c++) {
        const row = zero();
        for (let k = 1; k <= nums[c]; k++) row[(c + k) % 26] += 1n;
        power.push(row);
    }
    // counts[d]: how many letters d the string has now. Apply the step t times by squaring it.
    let counts = zero();
    for (const ch of s) counts[ch.charCodeAt(0) - 97] += 1n;
    let e = t;
    while (e > 0) {
        if (e & 1) {
            const next = zero();
            for (let c = 0; c < 26; c++) {
                for (let d = 0; d < 26; d++) next[d] = (next[d] + counts[c] * power[c][d]) % MOD;
            }
            counts = next;
        }
        const squared = [];
        for (let i = 0; i < 26; i++) {
            const row = zero();
            for (let k = 0; k < 26; k++) {
                if (power[i][k] === 0n) continue;
                for (let j = 0; j < 26; j++) row[j] = (row[j] + power[i][k] * power[k][j]) % MOD;
            }
            squared.push(row);
        }
        power = squared;
        e >>= 1;
    }
    let total = 0n;
    for (const x of counts) total = (total + x) % MOD;
    return Number(total);
}

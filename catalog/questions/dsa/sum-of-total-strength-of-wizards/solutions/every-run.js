/**
 * @param {number[]} strength
 * @return {number}
 */
function totalStrength(strength) {
    // A score can pass 2^53, so the scores and their total use BigInt.
    const MOD = 1000000007n;
    let total = 0n;
    const n = strength.length;
    for (let start = 0; start < n; start++) {
        let weakest = strength[start];
        let runSum = 0;
        for (let end = start; end < n; end++) {
            runSum += strength[end];
            weakest = Math.min(weakest, strength[end]);
            const score = BigInt(weakest) * BigInt(runSum);
            total = (total + score) % MOD;
        }
    }
    return Number(total);
}

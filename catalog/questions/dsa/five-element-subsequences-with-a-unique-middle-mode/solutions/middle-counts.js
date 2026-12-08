/**
 * @param {number[]} nums
 * @return {number}
 */
function subsequencesWithMiddleMode(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    const uniq = [...new Set(nums)].sort((p, q) => p - q);
    const d = uniq.length;
    const index = new Map(uniq.map((v, i) => [v, i]));
    const a = nums.map((v) => index.get(v));
    const total = new Array(d).fill(0);
    for (const v of a) total[v]++;
    const left = new Array(d).fill(0);
    let answer = 0;
    // Fix the middle pick at position j. Two picks come from the left, two from the right.
    for (let j = 0; j < n; j++) {
        const x = a[j];
        const lx = left[x];
        const rx = total[x] - lx - 1;
        const nl = j - lx;
        const nr = (n - 1 - j) - rx;
        // Sums over the other values: pairs of equal values on each side, and the sums that count
        // pairs of picks with two different values, which the one-copy case needs.
        let s2l = 0;
        let s2r = 0;
        let a1 = 0;
        let b1 = 0;
        for (let v = 0; v < d; v++) {
            if (v === x) continue;
            const lv = left[v];
            const rv = total[v] - lv;
            const pl = lv * (lv - 1) / 2;
            const pr = rv * (rv - 1) / 2;
            s2l += pl;
            s2r += pr;
            a1 += lv * ((nr - rv) * (nr - rv - 1) / 2 + pr);
            b1 += rv * ((nl - lv) * (nl - lv - 1) / 2 + pl);
        }
        const pairL = lx * (lx - 1) / 2;
        const pairR = rx * (rx - 1) / 2;
        const pick2L = nl * (nl - 1) / 2;
        const pick2R = nr * (nr - 1) / 2;
        let count = pairL * pairR; // all four picks equal x
        count += pairL * rx * nr + lx * nl * pairR; // three picks equal x
        count += pairL * pick2R + pick2L * pairR + lx * nl * rx * nr; // two picks equal x
        count += lx * (a1 - s2r * nl) + rx * (b1 - s2l * nr); // one pick equals x, the other three differ
        answer += count;
        left[x]++;
    }
    return answer % MOD;
}

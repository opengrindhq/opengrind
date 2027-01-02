/**
 * @param {number} n
 * @param {number[][]} paths
 * @return {number}
 */
function longestCommonSubpath(n, paths) {
    // Two primes below 2^26: a combined key stays under 2^53, so JavaScript numbers hold it exactly.
    const M1 = 67108859, M2 = 33554393, B1 = 131, B2 = 137;
    let shortest = Infinity;
    for (const p of paths) shortest = Math.min(shortest, p.length);
    const pow1 = [1], pow2 = [1];
    for (let i = 1; i <= shortest; i++) {
        pow1.push((pow1[i - 1] * B1) % M1);
        pow2.push((pow2[i - 1] * B2) % M2);
    }
    const h1 = [], h2 = [];
    for (const p of paths) {
        const a = [0], b = [0];
        for (let i = 0; i < p.length; i++) {
            a.push((a[i] * B1 + p[i] + 1) % M1);
            b.push((b[i] * B2 + p[i] + 1) % M2);
        }
        h1.push(a);
        h2.push(b);
    }
    let lo = 0, hi = shortest;
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        let common = null;
        for (let r = 0; r < paths.length; r++) {
            const keys = new Set();
            for (let s = 0; s + mid <= paths[r].length; s++) {
                const end = s + mid;
                const a = ((h1[r][end] - ((h1[r][s] * pow1[mid]) % M1)) % M1 + M1) % M1;
                const b = ((h2[r][end] - ((h2[r][s] * pow2[mid]) % M2)) % M2 + M2) % M2;
                const key = a * M2 + b;
                keys.add(key);
            }
            common = common === null ? keys : new Set([...common].filter((v) => keys.has(v)));
            if (common.size === 0) break;
        }
        if (common !== null && common.size > 0) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}

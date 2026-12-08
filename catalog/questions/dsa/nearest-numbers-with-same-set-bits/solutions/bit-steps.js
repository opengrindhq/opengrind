/**
 * @param {number} n
 * @return {number[]}
 */
function nearestSameBits(n) {
    const c = n & -n;
    const r = n + c;
    const nxt = Math.floor(((r ^ n) >> 2) / c) | r;
    let prev = -1;
    for (let i = 1; i <= 30; i++) {
        if (((n >> i) & 1) === 0) continue;
        let p = 1;
        for (let b = 0; b < i; b++) p += (n >> b) & 1;
        if (p <= i) {
            prev = ((n >> (i + 1)) << (i + 1)) | ((1 << i) - (1 << (i - p)));
            break;
        }
    }
    return [nxt, prev];
}

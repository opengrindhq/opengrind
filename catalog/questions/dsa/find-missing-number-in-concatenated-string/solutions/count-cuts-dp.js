/**
 * @param {string} s
 * @return {number}
 */
function findMissing(s) {
    const n = s.length;
    const ok = (i, j) => j - i === 1 || s[i] !== '0';
    const at = (p, L, k) => (p * 7 + L) * 2 + k;
    const cnt = new Array((n + 1) * 14).fill(0);
    const val = new Array((n + 1) * 14).fill(0);
    for (let L = 1; L <= 6; L++) cnt[at(n, L, 1)] = 1;
    for (let p = n - 1; p >= 1; p--) {
        for (let L = 1; L <= Math.min(6, p); L++) {
            if (!ok(p - L, p)) continue;
            const v = Number(s.slice(p - L, p));
            const plain = v + 1, skip = v + 2;
            for (let k = 0; k < 2; k++) {
                let count = 0, skipped = 0;
                for (let M = 1; M <= 6; M++) {
                    if (p + M > n || !ok(p, p + M)) continue;
                    const w = Number(s.slice(p, p + M));
                    if (w === plain) {
                        const c = cnt[at(p + M, M, k)];
                        if (c) { count += c; skipped = val[at(p + M, M, k)]; }
                    } else if (w === skip && k === 0) {
                        const c = cnt[at(p + M, M, 1)];
                        if (c) { count += c; skipped = plain; }
                    }
                }
                cnt[at(p, L, k)] = Math.min(count, 2);
                val[at(p, L, k)] = skipped;
            }
        }
    }
    let total = 0, answer = 0;
    for (let first = 1; first <= Math.min(6, n); first++) {
        if (!ok(0, first)) continue;
        const c = cnt[at(first, first, 0)];
        if (c) { total += c; answer = val[at(first, first, 0)]; }
    }
    return total === 1 ? answer : -1;
}

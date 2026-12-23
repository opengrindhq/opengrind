/**
 * @param {string} s
 * @return {number}
 */
function minFlips(s) {
    const n = s.length;
    let best = n;
    for (let r = 0; r < n; r++) {
        const t = s.slice(r) + s.slice(0, r);
        // differ is the flips to reach 0101...; every other position differs from 1010...
        let differ = 0;
        for (let i = 0; i < n; i++) {
            if (t[i] !== String(i % 2)) differ++;
        }
        const other = n - differ;
        best = Math.min(best, differ, other);
    }
    return best;
}

/**
 * @param {string} s
 * @return {number}
 */
function numberOfSubstrings(s) {
    const n = s.length;
    const zerosAt = [];
    for (let i = 0; i < n; i++) {
        if (s[i] === '0') zerosAt.push(i);
    }
    const m = zerosAt.length;
    zerosAt.push(n); // sentinel, so the zero after the last one is always there
    let total = 0;
    let zerosBefore = 0; // index in zerosAt of the first zero at or after the start
    for (let start = 0; start < n; start++) {
        const k = zerosBefore;
        total += zerosAt[k] - start; // substrings with no zeros always count
        for (let z = 1; k + z - 1 < m; z++) {
            // With z zeros, the substring needs at least z * z ones, so its end is at least this far on.
            const need = start + z * z + z - 1;
            if (need > n - 1) break;
            const lo = Math.max(zerosAt[k + z - 1], need);
            const hi = zerosAt[k + z] - 1;
            if (lo <= hi) total += hi - lo + 1;
        }
        if (s[start] === '0') zerosBefore++;
    }
    return total;
}

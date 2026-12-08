/**
 * @param {string} s
 * @return {number}
 */
function beautySum(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        const counts = new Array(26).fill(0);
        for (let end = start; end < n; end++) {
            counts[s.charCodeAt(end) - 97]++;
            let hi = 0, lo = Infinity;
            for (const c of counts) {
                if (c > 0) {
                    hi = Math.max(hi, c);
                    lo = Math.min(lo, c);
                }
            }
            total += hi - lo;
        }
    }
    return total;
}

function countSubstrings(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            // Walk in from both ends while the two letters match.
            let lo = start, hi = end;
            while (lo < hi && s[lo] === s[hi]) {
                lo++;
                hi--;
            }
            if (lo >= hi) {
                total++;
            }
        }
    }
    return total;
}

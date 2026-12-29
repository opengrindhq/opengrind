function palindromicSubstrings(s) {
    const found = new Set();
    const n = s.length;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            const piece = s.slice(start, end + 1);
            let lo = start, hi = end;
            while (lo < hi && s[lo] === s[hi]) {
                lo++;
                hi--;
            }
            if (lo >= hi) found.add(piece);
        }
    }
    return [...found].sort();
}

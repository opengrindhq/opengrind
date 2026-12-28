function countSubstrings(s, t) {
    const n = s.length, m = t.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let matched = 0;
        let end = n;
        for (let r = start; r < n; r++) {
            if (s[r] === t[matched]) {
                matched++;
                if (matched === m) {
                    end = r;
                    break;
                }
            }
        }
        const good = end - start;
        total += good;
    }
    return total;
}

function hasSubsequence(text, pattern) {
    let matched = 0;
    for (const ch of text) {
        if (ch === pattern[matched]) {
            matched++;
            if (matched === pattern.length) {
                return true;
            }
        }
    }
    return false;
}

function countSubstrings(s, t) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let good = 0;
        for (let end = start; end < n; end++) {
            if (!hasSubsequence(s.slice(start, end + 1), t)) {
                good++;
            }
        }
        total += good;
    }
    return total;
}

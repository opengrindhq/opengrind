function countSubstrings(s, c) {
    let count = 0;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        if (s[start] !== c) continue;
        for (let end = start; end < n; end++) {
            if (s[end] === c) count++;
        }
    }
    return count;
}

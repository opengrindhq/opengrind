function countMatches(s, u) {
    const n = s.length, m = u.length;
    let count = 0;
    for (let start = 0; start + m <= n; start++) {
        // The first place where the window and u differ.
        let p = 0;
        while (p < m && s[start + p] === u[p]) p++;

        // Only a swap of that letter with the next one can repair it. The rest must already agree.
        let end = p;
        if (p + 1 < m && s[start + p] === u[p + 1] && s[start + p + 1] === u[p]) {
            end = p + 2;
            while (end < m && s[start + end] === u[end]) end++;
        }

        if (end === m) count++;
    }
    return count;
}

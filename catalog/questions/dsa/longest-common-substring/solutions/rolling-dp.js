function longestCommonSubstring(str1, str2) {
    const n = str1.length, m = str2.length;
    let best = 0;
    // prev[j]: the length of the shared run ending at letter i - 1 of str1 and letter j of str2.
    let prev = new Array(m + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        const a = str1[i - 1];
        const cur = new Array(m + 1).fill(0);
        for (let j = 1; j <= m; j++) {
            const b = str2[j - 1];
            const before = prev[j - 1];  // the run ending one letter earlier in both strings
            if (a === b) {
                cur[j] = before + 1;
                best = Math.max(best, cur[j]);
            } else {
                cur[j] = 0;  // no shared run ends at two different letters
            }
        }
        prev = cur;
    }
    return best;
}

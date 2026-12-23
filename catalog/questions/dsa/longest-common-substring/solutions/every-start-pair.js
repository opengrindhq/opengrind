function longestCommonSubstring(str1, str2) {
    const n = str1.length, m = str2.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            let k = 0;  // letters matched side by side from i and j
            while (i + k < n && j + k < m && str1[i + k] === str2[j + k]) {
                k++;
            }
            best = Math.max(best, k);
        }
    }
    return best;
}

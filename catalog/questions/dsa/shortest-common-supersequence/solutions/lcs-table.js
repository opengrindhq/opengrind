function shortestCommonSupersequence(str1, str2) {
    const n = str1.length, m = str2.length;
    // shared[i][j] is the longest run str1[i:] and str2[j:] can share in order.
    const shared = Array.from({length: n + 1}, () => new Array(m + 1).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        for (let j = m - 1; j >= 0; j--) {
            shared[i][j] = str1[i] === str2[j]
                ? shared[i + 1][j + 1] + 1
                : Math.max(shared[i + 1][j], shared[i][j + 1]);
        }
    }
    const out = [];
    let i = 0, j = 0;
    while (i < n && j < m) {
        if (str1[i] === str2[j]) {
            out.push(str1[i]);
            i++;
            j++;
        } else if (shared[i + 1][j] >= shared[i][j + 1]) {
            out.push(str1[i]);
            i++;
        } else {
            out.push(str2[j]);
            j++;
        }
    }
    return out.join("") + str1.slice(i) + str2.slice(j);
}

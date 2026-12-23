function shortestCommonSupersequence(str1, str2) {
    const n = str1.length, m = str2.length;
    // shared[i][j] is the most letters str1[i:] and str2[j:] can share in order.
    const shared = Array.from({length: n + 1}, () => new Array(m + 1).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        for (let j = m - 1; j >= 0; j--) {
            const a = str1[i], b = str2[j];
            let most;
            if (a === b) {
                const corner = shared[i + 1][j + 1];
                most = corner + 1;
            } else {
                const below = shared[i + 1][j], right = shared[i][j + 1];
                most = Math.max(below, right);
            }
            shared[i][j] = most;
        }
    }
    const out = [];
    let i = 0, j = 0;
    while (i < n && j < m) {
        const a = str1[i], b = str2[j];
        if (a === b) {
            out.push(a);
            i++;
            j++;
        } else {
            const below = shared[i + 1][j], right = shared[i][j + 1];
            if (below >= right) {
                out.push(a);
                i++;
            } else {
                out.push(b);
                j++;
            }
        }
    }
    // At most one of the two words has letters left.
    const rest = str1.slice(i) + str2.slice(j);
    out.push(...rest);
    return out.join("");
}

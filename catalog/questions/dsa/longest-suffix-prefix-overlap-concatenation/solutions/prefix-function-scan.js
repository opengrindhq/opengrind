function joinByOverlap(str1, str2) {
    const first = overlap(str1, str2);
    const second = overlap(str2, str1);
    return first >= second ? str1 + str2 : str2 + str1;
}

// Longest prefix of b that is also a suffix of a.
function overlap(a, b) {
    const m = b.length;
    const pi = new Array(m).fill(0);
    let k = 0;
    for (let i = 1; i < m; i++) {
        while (k > 0 && b[i] !== b[k]) k = pi[k - 1];
        if (b[i] === b[k]) k++;
        pi[i] = k;
    }
    k = 0;
    for (const ch of a) {
        if (k === m) k = pi[k - 1];
        while (k > 0 && b[k] !== ch) k = pi[k - 1];
        if (b[k] === ch) k++;
    }
    return k;
}

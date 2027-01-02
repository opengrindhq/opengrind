function joinByOverlap(str1, str2) {
    const first = overlap(str1, str2);
    const second = overlap(str2, str1);
    return first >= second ? str1 + str2 : str2 + str1;
}

// Longest prefix of b that is also a suffix of a.
function overlap(a, b) {
    const n = a.length, m = b.length;
    const fail = failTable(b);
    let k = 0;
    let start = 0;
    for (let i = 0; i < n; i++) {
        if (k === m) k = fail[k - 1];
        while (k > 0 && b[k] !== a[i]) k = fail[k - 1];
        if (b[k] === a[i]) k++;
        start = i - k + 1;  // the earliest start in a that still fits b
    }
    return n - start;
}

// table[i] is the length of the longest shorter prefix of s that also ends at letter i.
function failTable(s) {
    const table = new Array(s.length).fill(0);
    let k = 0;
    for (let i = 1; i < s.length; i++) {
        while (k > 0 && s[i] !== s[k]) k = table[k - 1];
        if (s[i] === s[k]) k++;
        table[i] = k;
    }
    return table;
}

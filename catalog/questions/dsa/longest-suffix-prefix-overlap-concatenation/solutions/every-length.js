function joinByOverlap(str1, str2) {
    const first = overlap(str1, str2);
    const second = overlap(str2, str1);
    return first >= second ? str1 + str2 : str2 + str1;
}

// Longest prefix of b that is also a suffix of a.
function overlap(a, b) {
    const n = a.length;
    for (let length = Math.min(n, b.length); length > 0; length--) {
        const start = n - length;  // the suffix of this length begins here
        let same = 0;
        while (same < length && a[start + same] === b[same]) same++;
        const missing = length - same;  // letters not agreed on
        if (missing === 0) return length;
    }
    return 0;
}

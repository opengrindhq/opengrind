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
        const same = agreeing(a, start, b);
        if (same === length) return length;
    }
    return 0;
}

// How many letters agree from the front when b is laid under a at start.
function agreeing(a, start, b) {
    let i = 0;
    while (start + i < a.length && a[start + i] === b[i]) i++;
    return i;
}

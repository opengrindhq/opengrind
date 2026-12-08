function numSplits(s) {
    const n = s.length;
    // right[i] is the number of different letters in s[i:].
    const right = new Array(n + 1).fill(0);
    const seen = new Set();
    for (let i = n - 1; i >= 0; i--) {
        seen.add(s[i]);
        right[i] = seen.size;
    }
    const left = new Set();
    let good = 0;
    for (let i = 0; i + 1 < n; i++) {
        left.add(s[i]);
        if (left.size === right[i + 1]) good++;
    }
    return good;
}

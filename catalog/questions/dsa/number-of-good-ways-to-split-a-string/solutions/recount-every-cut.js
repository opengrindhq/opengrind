function numSplits(s) {
    const n = s.length;
    let good = 0;
    for (let i = 1; i < n; i++) {
        // The cut before position i leaves s[0..i-1] on the left and s[i..n-1] on the right.
        const left = new Set(s.slice(0, i));
        const right = new Set(s.slice(i));
        if (left.size === right.size) good++;
    }
    return good;
}

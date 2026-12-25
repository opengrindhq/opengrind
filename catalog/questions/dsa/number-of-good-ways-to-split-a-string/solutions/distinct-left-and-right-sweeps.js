function numSplits(s) {
    const n = s.length;
    // right[j] is the number of different letters in s[j..n-1].
    const right = new Array(n + 1).fill(0);
    const seen = new Set();
    for (let j = n - 1; j >= 0; j--) {
        seen.add(s[j]);
        right[j] = seen.size;
    }
    const left = new Set();
    let good = 0;
    for (let i = 0; i + 1 < n; i++) {
        left.add(s[i]);
        // The cut after position i leaves s[0..i] on the left and s[i+1..n-1] on the right.
        const leftCount = left.size;
        const rightCount = right[i + 1];
        if (leftCount === rightCount) good++;
    }
    return good;
}

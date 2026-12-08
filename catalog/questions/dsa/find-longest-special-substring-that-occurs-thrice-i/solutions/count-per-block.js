function maximumLength(s) {
    const n = s.length;
    // counts[letter][k]: places where a piece of k copies of that letter starts, summed over every stretch of it.
    const counts = Array.from({ length: 26 }, () => new Array(n + 1).fill(0));
    let start = 0;
    while (start < n) {
        let end = start;
        while (end < n && s[end] === s[start]) end++;
        const block = end - start;
        const table = counts[s.charCodeAt(start) - 97];
        // A stretch of length `block` holds block - k + 1 pieces of length k, overlaps included.
        for (let k = 1; k <= block; k++) table[k] += block - k + 1;
        start = end;
    }
    let best = -1;
    for (const table of counts) {
        for (let k = n; k >= 1; k--) {
            if (table[k] >= 3) {
                best = Math.max(best, k);
                break;
            }
        }
    }
    return best;
}

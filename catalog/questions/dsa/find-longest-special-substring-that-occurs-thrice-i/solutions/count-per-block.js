function maximumLength(s) {
    const n = s.length;
    // counts[letter][k]: copies of the piece of length k made of that letter, added up over every stretch of it.
    const counts = Array.from({ length: 26 }, () => new Array(n + 1).fill(0));
    let start = 0;
    while (start < n) {
        let end = start;
        while (end < n && s[end] === s[start]) end++;
        const stretch = end - start;
        const table = counts[s.charCodeAt(start) - 97];
        // A stretch holds stretch - k + 1 copies of the piece of length k, overlaps included.
        for (let k = 1; k <= stretch; k++) {
            const copies = stretch - k + 1;
            table[k] += copies;
        }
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

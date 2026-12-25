function wordWrap(words, width) {
    const n = words.length;
    // best[i] is the least cost for the words from i to the end. -1 means not filled yet.
    const best = new Array(n + 1).fill(-1);
    best[n] = 0;
    for (let start = n - 1; start >= 0; start--) {
        let used = 0;  // the line's length so far
        for (let end = start; end < n; end++) {
            if (end > start) used++;  // the space before this word
            used += words[end].length;
            const spare = width - used;
            if (spare < 0) break;  // adding more words only makes the line longer
            const cost = spare * spare * spare;
            const tail = end + 1;
            const after = best[tail];
            const total = cost + after;
            if (best[start] < 0 || total < best[start]) best[start] = total;
        }
    }
    return best[0];
}

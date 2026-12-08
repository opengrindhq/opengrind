function wordWrap(words, width) {
    const n = words.length;
    // best[i] is the least cost for the words from i to the end.
    const best = new Array(n + 1).fill(0);
    for (let start = n - 1; start >= 0; start--) {
        let bestHere = -1;
        let used = -1;
        for (let end = start; end < n; end++) {
            used += words[end].length + 1;
            if (used > width) break;
            const spare = width - used;
            const cost = spare * spare * spare;
            const candidate = cost + best[end + 1];
            if (bestHere < 0 || candidate < bestHere) bestHere = candidate;
        }
        best[start] = bestHere;
    }
    return best[0];
}

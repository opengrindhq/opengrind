function maximumLength(s) {
    const n = s.length;
    let best = -1;
    // Three copies need three starts, so the length is at most n - 2.
    for (let size = 1; size <= n - 2; size++) {
        const counts = new Array(26).fill(0);
        let start = 0;  // where the current block of one letter begins
        for (let end = 0; end < n; end++) {
            if (s[end] !== s[start]) start = end;
            // A copy ends here when the block has reached at least this size.
            if (end - start + 1 >= size) counts[s.charCodeAt(end) - 97]++;
        }
        const most = Math.max(...counts);
        if (most >= 3) best = size;
    }
    return best;
}

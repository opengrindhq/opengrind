function fewestBalancedPieces(s) {
    const n = s.length;
    // best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
    const best = new Array(n + 1).fill(n);
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        const counts = new Array(26).fill(0);
        let distinct = 0;
        let most = 0;
        // The piece is the letters from start up to, not including, end. Each pass adds one letter to it.
        for (let end = start + 1; end <= n; end++) {
            const letter = s.charCodeAt(end - 1) - 97;
            if (counts[letter] === 0) distinct++;
            counts[letter]++;
            most = Math.max(most, counts[letter]);
            const length = end - start;
            // The piece is balanced when all `distinct` letters appear `most` times.
            const full = distinct * most;
            if (full === length) {
                const pieces = best[start] + 1;
                best[end] = Math.min(best[end], pieces);
            }
        }
    }
    return best[n];
}

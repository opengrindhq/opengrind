function fewestBalancedPieces(s) {
    const n = s.length;
    // best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
    const best = new Array(n + 1).fill(n);
    best[0] = 0;
    for (let end = 1; end <= n; end++) {
        for (let start = 0; start < end; start++) {
            // Count the letters of the last piece, from start up to, not including, end, from scratch.
            const counts = new Array(26).fill(0);
            for (let i = start; i < end; i++) counts[s.charCodeAt(i) - 97]++;
            let least = n;
            let most = 0;
            for (const count of counts) {
                if (count > 0) least = Math.min(least, count);
                most = Math.max(most, count);
            }
            if (least === most) {
                const pieces = best[start] + 1;
                best[end] = Math.min(best[end], pieces);
            }
        }
    }
    return best[n];
}

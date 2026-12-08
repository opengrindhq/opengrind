function fewestBalancedPieces(s) {
    const n = s.length;
    const best = new Array(n + 1).fill(n);
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        const counts = new Array(26).fill(0);
        let distinct = 0;
        let most = 0;
        for (let end = start; end < n; end++) {
            const letter = s.charCodeAt(end) - 97;
            if (counts[letter] === 0) distinct++;
            counts[letter]++;
            most = Math.max(most, counts[letter]);
            if (distinct * most === end - start + 1) {
                best[end + 1] = Math.min(best[end + 1], best[start] + 1);
            }
        }
    }
    return best[n];
}

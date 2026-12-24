function partitionString(s) {
    const n = s.length;
    const best = new Array(n + 1).fill(1e9);  // best[i]: the fewest pieces for the first i letters
    best[0] = 0;
    let start = 0;  // where the last piece of this best cover begins
    for (let i = 1; i <= n; i++) {
        for (let j = 0; j < i; j++) {
            const piece = s.slice(j, i);
            if (new Set(piece).size === piece.length && best[j] + 1 < best[i]) {
                best[i] = best[j] + 1;
                start = j;
            }
        }
    }
    return best[n];
}

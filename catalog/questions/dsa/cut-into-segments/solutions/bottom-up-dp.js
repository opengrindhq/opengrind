function maxSegments(n, x, y, z) {
    const best = new Array(n + 1).fill(-1);  // -1 marks a length that can't be cut exactly
    best[0] = 0;
    const pieces = [x, y, z];
    for (let length = 1; length <= n; length++) {
        let most = -1;
        for (const piece of pieces) {
            if (piece <= length) {
                const left = length - piece;
                if (best[left] >= 0) {
                    most = Math.max(most, best[left] + 1);
                }
            }
        }
        best[length] = most;
    }
    return best[n];
}

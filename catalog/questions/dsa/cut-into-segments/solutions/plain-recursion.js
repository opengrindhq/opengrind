function maxSegments(n, x, y, z) {
    const pieces = [x, y, z];

    // Most pieces that use up exactly `rest`, or -1 if it can't be cut exactly.
    function mostPieces(rest) {
        if (rest === 0) {
            return 0;
        }
        let most = -1;
        for (const piece of pieces) {
            if (piece <= rest) {
                const left = rest - piece;
                const after = mostPieces(left);  // pieces in what is left
                if (after >= 0) {
                    const count = after + 1;
                    most = Math.max(most, count);
                }
            }
        }
        return most;
    }

    return mostPieces(n);
}

function longestBuiltString(x, y, z) {
    function mostPieces(aa, bb, ab, last) {
        // The most pieces that can still be added after `last`, with these many of each kind left.
        const left = aa + bb + ab;
        if (left === 0) return 0; // Every piece is used, so nothing can be added.
        let most = 0;
        if (last === "AA") {
            // The string ends in A A, so only BB can follow.
            if (bb > 0) most = 1 + mostPieces(aa, bb - 1, ab, "BB");
            return most;
        }
        // The string is empty or ends in B, so AA and AB both fit.
        if (aa > 0) most = Math.max(most, 1 + mostPieces(aa - 1, bb, ab, "AA"));
        if (ab > 0) most = Math.max(most, 1 + mostPieces(aa, bb, ab - 1, "AB"));
        // BB fits here only as the very first piece.
        if (last === "" && bb > 0) most = Math.max(most, 1 + mostPieces(aa, bb - 1, ab, "BB"));
        return most;
    }
    return 2 * mostPieces(x, y, z, "");
}

function minInsertions(s) {
    function cost(piece) {
        // An empty piece or a single letter already reads the same both ways.
        if (piece.length <= 1) return 0;
        const first = piece[0], last = piece[piece.length - 1];
        if (first === last) {
            // The two ends are partners, so both are dealt with for free.
            const inside = cost(piece.slice(1, -1));
            return inside;
        }
        // A copy of the first letter goes at the end.
        const tail = cost(piece.slice(1));
        // Or a copy of the last letter goes at the front.
        const head = cost(piece.slice(0, -1));
        return 1 + Math.min(tail, head);
    }
    return cost(s);
}

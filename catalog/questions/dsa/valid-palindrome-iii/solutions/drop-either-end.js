function isKPalindrome(s, k) {
    const fits = (piece, budget) => {
        // An empty piece or a single letter already reads the same both ways.
        if (piece.length <= 1) return true;
        const first = piece[0], last = piece[piece.length - 1];
        // The two ends are partners: both stay, for free.
        if (first === last) return fits(piece.slice(1, -1), budget);
        if (budget === 0) return false;
        // The ends can't both stay. Remove the first, or else the last.
        if (fits(piece.slice(1), budget - 1)) return true;
        return fits(piece.slice(0, -1), budget - 1);
    };
    return fits(s, k);
}

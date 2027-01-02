/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function minimumChanges(s, k) {
    const INF = 1000000000;
    const n = s.length;

    // Written in rows of d letters, each group is a column. Compare every row with its mirror row.
    function changesFor(piece, d) {
        const rows = piece.length / d;
        let changes = 0;
        for (let group = 0; group < d; group++) {
            for (let top = 0; top < Math.floor(rows / 2); top++) {
                const bottom = rows - 1 - top;
                const i = top * d + group;
                const j = bottom * d + group;
                const upper = piece[i];
                const lower = piece[j];
                const differ = upper !== lower ? 1 : 0;
                changes += differ;
            }
        }
        return changes;
    }

    // Fewest changes that make this piece a semi-palindrome. One letter has no d to try, so it stays at INF.
    function piecePrice(piece) {
        const length = piece.length;
        let price = INF;
        for (let d = 1; d < length; d++) {
            if (length % d === 0) price = Math.min(price, changesFor(piece, d));
        }
        return price;
    }

    // Fewest changes to cut s from start into this many pieces, trying every place to end the first one.
    function fewest(start, pieces) {
        if (pieces <= 1) return piecePrice(s.slice(start));
        let best = INF;
        // Every piece takes two letters or more, so leave two for each piece still to come.
        for (let end = start + 2; end <= n - 2 * (pieces - 1); end++) {
            const piece = s.slice(start, end);
            const price = piecePrice(piece);
            const rest = fewest(end, pieces - 1);
            const total = price + rest;
            best = Math.min(best, total);
        }
        return best;
    }

    return fewest(0, k);
}

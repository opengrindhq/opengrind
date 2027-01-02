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

    // prices[i][j]: fewest changes that make the piece s[i..j] a semi-palindrome.
    const prices = Array.from({ length: n }, () => new Array(n).fill(INF));
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            prices[i][j] = piecePrice(s.slice(i, j + 1));
        }
    }
    // best[end]: fewest changes to cut the first `end` letters into the current number of pieces.
    let best = new Array(n + 1).fill(INF);
    for (let end = 1; end <= n; end++) best[end] = prices[0][end - 1];
    for (let pieces = 2; pieces <= k; pieces++) {
        const row = new Array(n + 1).fill(INF);
        for (let end = 2 * pieces; end <= n; end++) {
            for (let start = 2 * (pieces - 1); start < end - 1; start++) {
                // The last piece is s[start..end-1]. The letters before it form one piece fewer.
                const before = best[start];
                const price = prices[start][end - 1];
                const total = before + price;
                row[end] = Math.min(row[end], total);
            }
        }
        best = row;
    }
    return best[n];
}

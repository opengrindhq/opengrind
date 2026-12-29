function encodeString(s) {
    const n = s.length;
    // best[i][j] is the shortest encoding of s[i..j].
    const best = Array.from({ length: n }, () => new Array(n).fill(""));
    for (let j = 0; j < n; j++) {
        best[j][j] = s[j];
        for (let i = j - 1; i >= 0; i--) {
            const piece = s.slice(i, j + 1);
            const size = piece.length;
            let form = piece;
            for (let k = i; k < j; k++) {
                const join = best[i][k] + best[k + 1][j]; // cut after place k
                if (join.length < form.length) form = join;
            }
            // Where the piece first shows up again in itself written twice: its shortest repeating part.
            const part = (piece + piece).indexOf(piece, 1);
            if (part < size) {
                const repeated = `${size / part}[${best[i][i + part - 1]}]`;
                if (repeated.length < form.length) form = repeated;
            }
            best[i][j] = form;
        }
    }
    return best[0][n - 1];
}

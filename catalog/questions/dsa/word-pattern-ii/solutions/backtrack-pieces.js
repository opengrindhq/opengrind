function wordPatternMatch(pattern, s) {
    const toPiece = new Map();
    const used = new Set();

    function go(p, pos) {
        if (p === pattern.length) return pos === s.length;
        const ch = pattern[p];
        if (toPiece.has(ch)) {
            const piece = toPiece.get(ch);
            return s.startsWith(piece, pos) && go(p + 1, pos + piece.length);
        }
        for (let end = pos + 1; end <= s.length; end++) {
            const piece = s.slice(pos, end);
            if (used.has(piece)) continue;
            toPiece.set(ch, piece);
            used.add(piece);
            if (go(p + 1, end)) return true;
            toPiece.delete(ch);
            used.delete(piece);
        }
        return false;
    }

    return go(0, 0);
}

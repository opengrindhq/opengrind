function wordPatternMatch(pattern, s) {
    const toPiece = new Map();
    const used = new Set();

    function go(p, pos) {
        if (p === pattern.length) {
            const done = pos === s.length;
            return done;
        }
        const ch = pattern[p];
        if (toPiece.has(ch)) {
            const piece = toPiece.get(ch);
            const end = pos + piece.length;
            const allowed = s.startsWith(piece, pos);
            return allowed && go(p + 1, end);
        }
        for (let end = pos + 1; end <= s.length; end++) {
            const piece = s.slice(pos, end);
            const allowed = !used.has(piece);
            if (!allowed) continue;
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

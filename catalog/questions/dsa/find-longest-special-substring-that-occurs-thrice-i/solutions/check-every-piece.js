function maximumLength(s) {
    const n = s.length;
    let best = -1;
    const counted = new Set();
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j <= n; j++) {
            const piece = s.slice(i, j);
            const size = piece.length;
            if (new Set(piece).size !== 1 || counted.has(piece)) continue;
            counted.add(piece);
            // Count every place the piece starts, overlaps included: one copy each.
            let copies = 0;
            for (let p = 0; p <= n - size; p++) {
                if (s.startsWith(piece, p)) copies++;
            }
            if (copies >= 3) best = Math.max(best, size);
        }
    }
    return best;
}

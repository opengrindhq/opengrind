function maxFreq(s, maxLetters, minSize, maxSize) {
    const counts = new Map();
    let best = 0;
    for (let start = 0; start + minSize <= s.length; start++) {
        const piece = s.substring(start, start + minSize);
        const distinct = new Set(piece).size;
        if (distinct <= maxLetters) {
            const count = (counts.get(piece) || 0) + 1;
            counts.set(piece, count);
            best = Math.max(best, count);
        }
    }
    return best;
}

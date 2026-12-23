function maxFreq(s, maxLetters, minSize, maxSize) {
    let best = 0;
    // Every allowed length gets its own full pass over the string.
    for (let size = minSize; size <= maxSize; size++) {
        const counts = new Map();
        for (let start = 0; start + size <= s.length; start++) {
            const piece = s.substring(start, start + size);
            const distinct = new Set(piece).size;
            if (distinct <= maxLetters) {
                const count = (counts.get(piece) || 0) + 1;
                counts.set(piece, count);
                best = Math.max(best, count);
            }
        }
    }
    return best;
}

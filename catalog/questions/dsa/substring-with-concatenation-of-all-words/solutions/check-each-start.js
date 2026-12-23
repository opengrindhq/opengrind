function findSubstring(s, words) {
    const k = words[0].length;
    const m = words.length;
    const n = s.length;
    const total = k * m; // the length of a joined run
    const want = new Map();
    for (const w of words) want.set(w, (want.get(w) || 0) + 1);
    const result = [];
    for (let start = 0; start + total <= n; start++) {
        const pieces = [];
        for (let j = 0; j < m; j++) pieces.push(s.slice(start + j * k, start + (j + 1) * k));
        const seen = new Map();
        for (const piece of pieces) seen.set(piece, (seen.get(piece) || 0) + 1);
        if (seen.size === want.size && [...want].every(([word, times]) => seen.get(word) === times)) {
            result.push(start);
        }
    }
    return result;
}

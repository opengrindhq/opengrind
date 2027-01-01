function convertLetters(s) {
    const base = 'A'.charCodeAt(0);
    const parts = [];
    for (const ch of s) {
        let piece;
        if (ch >= '0' && ch <= '9') {
            piece = ch;
        } else {
            // The codes of A to Z follow each other, so the gap from A is the number of letters after A.
            const code = ch.toUpperCase().charCodeAt(0);
            const gap = code - base;
            const position = gap + 1;
            piece = String(position);
        }
        parts.push(piece);
    }
    return parts.join('');
}

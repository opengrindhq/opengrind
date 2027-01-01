function convertLetters(s) {
    const alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
    const parts = [];
    for (const ch of s) {
        let piece;
        if (ch >= '0' && ch <= '9') {
            piece = ch;
        } else {
            const letter = ch.toUpperCase();
            let position = 0;
            for (const other of alphabet) {
                position++;
                if (other === letter) break;
            }
            piece = String(position);
        }
        parts.push(piece);
    }
    return parts.join('');
}

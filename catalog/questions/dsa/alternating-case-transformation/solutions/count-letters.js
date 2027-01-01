function alternatingCase(s) {
    const isLetter = (ch) => /[A-Za-z]/.test(ch);
    let out = '';
    let count = 0; // letters passed so far
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        if (isLetter(ch)) {
            const turn = count % 2; // 0: lowercase, 1: uppercase
            out += turn === 0 ? ch.toLowerCase() : ch.toUpperCase();
            count++;
        } else {
            out += ch;
        }
    }
    return out;
}

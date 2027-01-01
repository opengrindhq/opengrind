function alternatingCase(s) {
    const isLetter = (ch) => /[A-Za-z]/.test(ch);
    let out = '';
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        let before = 0; // letters before position i, counted again each time
        for (let j = 0; j < i; j++) {
            if (isLetter(s[j])) before++;
        }
        if (isLetter(ch)) {
            const turn = before % 2; // 0: lowercase, 1: uppercase
            out += turn === 0 ? ch.toLowerCase() : ch.toUpperCase();
        } else {
            out += ch;
        }
    }
    return out;
}

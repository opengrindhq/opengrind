function alternatingCase(s) {
    let out = '';
    let count = 0;
    for (const ch of s) {
        if (/[A-Za-z]/.test(ch)) {
            out += count % 2 === 0 ? ch.toLowerCase() : ch.toUpperCase();
            count++;
        } else {
            out += ch;
        }
    }
    return out;
}

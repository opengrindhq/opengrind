function extractHashtagStrings(rows) {
    const result = [];
    for (const row of rows) {
        for (const s of row) {
            for (let i = 0; i < s.length; i++) {
                if (s[i] === '#' && (i === 0 || s[i - 1] === ' ') && i + 1 < s.length && /[A-Za-z0-9]/.test(s[i + 1])) {
                    result.push(s);
                    break;
                }
            }
        }
    }
    return result;
}

function extractHashtagStrings(rows) {
    const result = [];
    for (const row of rows) {
        for (const s of row) {
            for (let i = 0; i < s.length; i++) {
                if (s[i] !== '#') continue;
                // Past either end of the string counts as a space.
                const before = i > 0 ? s[i - 1] : ' ';
                const after = i + 1 < s.length ? s[i + 1] : ' ';
                const isTag = before === ' ' && /[A-Za-z0-9]/.test(after);
                if (isTag) {
                    result.push(s);
                    break;
                }
            }
        }
    }
    return result;
}

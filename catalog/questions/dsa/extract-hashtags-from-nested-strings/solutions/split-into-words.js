function extractHashtagStrings(rows) {
    const result = [];
    for (const row of rows) {
        for (const s of row) {
            const words = s.split(' ');
            for (const word of words) {
                const isTag = word.length > 1 && word[0] === '#' && /[A-Za-z0-9]/.test(word[1]);
                if (isTag) {
                    result.push(s);
                    break;
                }
            }
        }
    }
    return result;
}

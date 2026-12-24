function wordPattern(pattern, s) {
    const words = s.split(" ");
    if (words.length !== pattern.length) {
        return false;
    }
    const m = words.length;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < m; j++) {
            const sameLetter = pattern[i] === pattern[j];
            const sameWord = words[i] === words[j];
            if (sameLetter !== sameWord) {
                return false;
            }
        }
    }
    return true;
}

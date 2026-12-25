function findAndReplacePattern(words, pattern) {
    const out = [];
    const n = pattern.length;
    for (const word of words) {
        let ok = true;
        for (let i = 0; i < n && ok; i++) {
            for (let j = i + 1; j < n && ok; j++) {
                const sameInPattern = pattern[i] === pattern[j];
                const sameInWord = word[i] === word[j];
                if (sameInPattern !== sameInWord) ok = false;
            }
        }
        if (ok) out.push(word);
    }
    return out;
}

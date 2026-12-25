function findAndReplacePattern(words, pattern) {
    function matches(word) {
        const n = pattern.length;
        for (let i = 0; i < n; i++) {
            for (let j = i + 1; j < n; j++) {
                const sameInPattern = pattern[i] === pattern[j];
                const sameInWord = word[i] === word[j];
                if (sameInPattern !== sameInWord) return false;
            }
        }
        return true;
    }

    return words.filter((word) => matches(word));
}

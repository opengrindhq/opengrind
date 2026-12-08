function wordsPresent(s, words) {
    return words.map(word => {
        for (let start = 0; start + word.length <= s.length; start++) {
            if (s.slice(start, start + word.length) === word) {
                return true;
            }
        }
        return false;
    });
}

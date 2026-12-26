function wordsPresent(s, words) {
    const result = [];
    for (const word of words) {
        let found = false;
        for (let start = 0; start + word.length <= s.length; start++) {
            if (s.slice(start, start + word.length) === word) {
                found = true;
                break;
            }
        }
        result.push(found);
    }
    return result;
}

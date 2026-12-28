function findAllOccurrences(s, words) {
    const n = s.length;
    const result = [];
    for (const word of words) {
        const m = word.length;
        const last = n - m; // the last start that leaves room for the word
        const hits = [];
        for (let start = 0; start <= last; start++) {
            let k = 0;
            while (k < m && s[start + k] === word[k]) k++;
            if (k === m) hits.push(start);
        }
        result.push(hits);
    }
    return result;
}

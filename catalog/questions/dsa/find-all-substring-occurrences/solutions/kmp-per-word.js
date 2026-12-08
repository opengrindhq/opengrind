function findAllOccurrences(s, words) {
    const result = [];
    for (const word of words) {
        const m = word.length;
        const fail = new Array(m).fill(0);
        let k = 0;
        for (let i = 1; i < m; i++) {
            while (k > 0 && word[i] !== word[k]) k = fail[k - 1];
            if (word[i] === word[k]) k++;
            fail[i] = k;
        }
        const hits = [];
        k = 0;
        for (let i = 0; i < s.length; i++) {
            while (k > 0 && s[i] !== word[k]) k = fail[k - 1];
            if (s[i] === word[k]) k++;
            if (k === m) {
                hits.push(i - m + 1);
                k = fail[k - 1];
            }
        }
        result.push(hits);
    }
    return result;
}

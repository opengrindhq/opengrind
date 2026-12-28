// k letters of word match so far. Returns how many match once letter is read too.
function growMatch(word, fail, k, letter) {
    while (k > 0 && letter !== word[k]) k = fail[k - 1];
    if (letter === word[k]) k++;
    return k;
}

// table[i] is the length of the longest shorter prefix of word that also ends at letter i.
function failTable(word) {
    const m = word.length;
    const table = new Array(m).fill(0);
    let k = 0;
    for (let i = 1; i < m; i++) {
        k = growMatch(word, table, k, word[i]);
        table[i] = k;
    }
    return table;
}

function startsOf(s, word) {
    const m = word.length;
    const fail = failTable(word);
    const hits = [];
    let start = 0; // where the word lies: the earliest start not ruled out yet
    for (let i = 0; i < s.length; i++) {
        const k = growMatch(word, fail, i - start, s[i]);
        let kept = k;
        if (k === m) {
            hits.push(start);
            kept = fail[k - 1]; // a match can begin inside the last one
        }
        start = i - kept + 1;
    }
    return hits;
}

function findAllOccurrences(s, words) {
    return words.map((word) => startsOf(s, word));
}

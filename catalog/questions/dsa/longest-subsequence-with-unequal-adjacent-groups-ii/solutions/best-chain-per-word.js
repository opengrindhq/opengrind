function getWordsInLongestSubsequence(words, groups) {
    const n = words.length;
    // best[i] is the length of the longest valid chain that ends at word i.
    // prev[i] is the position of the word just before it in that chain, or -1.
    const best = new Array(n).fill(1);
    const prev = new Array(n).fill(-1);
    let end = 0, endBest = 0;
    for (let i = 0; i < n; i++) {
        // Of the earlier words that may come right before word i, find the one with the longest chain.
        let before = -1, beforeBest = 0;
        for (let j = 0; j < i; j++) {
            if (groups[j] !== groups[i] && oneLetterApart(words[j], words[i])) {
                if (best[j] > beforeBest) {
                    before = j;
                    beforeBest = best[j];
                }
            }
        }
        best[i] = beforeBest + 1;
        prev[i] = before;
        if (best[i] > endBest) {
            end = i;
            endBest = best[i];
        }
    }
    // Walk back from the end of the longest chain.
    const picked = [];
    for (let at = end; at !== -1; at = prev[at]) {
        picked.push(words[at]);
    }
    return picked.reverse();
}

function oneLetterApart(a, b) {
    if (a.length !== b.length) return false;
    let diff = 0;
    for (let k = 0; k < a.length; k++) {
        if (a[k] !== b[k]) {
            diff++;
            if (diff > 1) return false;
        }
    }
    return diff === 1;
}

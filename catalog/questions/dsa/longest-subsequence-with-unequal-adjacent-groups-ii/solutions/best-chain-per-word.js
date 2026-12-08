function getWordsInLongestSubsequence(words, groups) {
    // best[i] is the length of the longest valid chain that ends at word i. before[i] is the word just before it.
    const n = words.length;
    const best = new Array(n).fill(1);
    const before = new Array(n).fill(-1);
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < i; j++) {
            if (best[j] + 1 > best[i] && groups[j] !== groups[i] && oneLetterApart(words[j], words[i])) {
                best[i] = best[j] + 1;
                before[i] = j;
            }
        }
    }
    let end = 0;
    for (let i = 1; i < n; i++) {
        if (best[i] > best[end]) end = i;
    }
    const picked = [];
    for (let at = end; at !== -1; at = before[at]) picked.push(words[at]);
    return picked.reverse();
}

function oneLetterApart(a, b) {
    if (a.length !== b.length) return false;
    let diff = 0;
    for (let k = 0; k < a.length; k++) {
        if (a[k] !== b[k] && ++diff > 1) return false;
    }
    return diff === 1;
}

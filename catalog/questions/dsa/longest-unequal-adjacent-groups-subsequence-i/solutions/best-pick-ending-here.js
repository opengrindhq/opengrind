function getLongestSubsequence(words, groups) {
    const best = [];
    const before = [];
    let end = 0;
    for (let i = 0; i < words.length; i++) {
        best.push(1);
        before.push(-1);
        for (let j = 0; j < i; j++) {
            if (groups[j] !== groups[i] && best[j] + 1 > best[i]) {
                best[i] = best[j] + 1;
                before[i] = j;
            }
        }
        if (best[i] > best[end]) end = i;
    }
    const picked = [];
    while (end !== -1) {
        picked.push(words[end]);
        end = before[end];
    }
    picked.reverse();
    return picked;
}

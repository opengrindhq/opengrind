function getLongestSubsequence(words, groups) {
    const picked = [words[0]];
    for (let i = 1; i < words.length; i++) {
        if (groups[i] !== groups[i - 1]) picked.push(words[i]);
    }
    return picked;
}

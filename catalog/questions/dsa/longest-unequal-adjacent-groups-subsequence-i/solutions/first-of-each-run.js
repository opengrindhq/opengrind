function getLongestSubsequence(words, groups) {
    const picked = [words[0]];
    for (let i = 1; i < words.length; i++) {
        const previous = groups[i - 1];
        const current = groups[i];
        if (current !== previous) picked.push(words[i]);
    }
    return picked;
}

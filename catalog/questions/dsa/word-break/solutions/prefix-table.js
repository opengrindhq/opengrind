function wordBreak(s, wordDict) {
    const words = new Set(wordDict);
    const longest = Math.max(...wordDict.map((word) => word.length));
    const can = new Array(s.length + 1).fill(false);
    can[0] = true;
    for (let end = 1; end <= s.length; end++) {
        for (let length = 1; length <= Math.min(longest, end); length++) {
            if (can[end - length] && words.has(s.slice(end - length, end))) {
                can[end] = true;
                break;
            }
        }
    }
    return can[s.length];
}

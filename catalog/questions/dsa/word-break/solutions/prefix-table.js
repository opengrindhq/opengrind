/**
 * @param {string} s
 * @param {string[]} wordDict
 * @return {boolean}
 */
function wordBreak(s, wordDict) {
    const words = new Set(wordDict);
    const longest = Math.max(...wordDict.map((word) => word.length));  // no piece longer than this can be a word
    const can = new Array(s.length + 1).fill(false);  // can[i]: the first i letters can be cut into words
    can[0] = true;  // no letters at all need no cut
    for (let end = 1; end <= s.length; end++) {
        for (let length = 1; length <= Math.min(longest, end); length++) {
            const start = end - length;  // the last piece is s[start:end]
            const piece = s.slice(start, end);
            if (can[start] && words.has(piece)) {
                can[end] = true;
                break;
            }
        }
    }
    return can[s.length];
}

function wordBreak(s, wordDict) {
    const words = new Set(wordDict);
    const memo = new Map();

    // Every way to cut the letters from start to the end, each as a list of pieces.
    function waysFrom(start) {
        if (start === s.length) return [[]]; // nothing left: one way, with no pieces
        if (!memo.has(start)) {
            const found = [];
            for (let end = start + 1; end <= s.length; end++) {
                const piece = s.slice(start, end);
                if (words.has(piece)) {
                    const rests = waysFrom(end);
                    const joined = rests.map((rest) => [piece, ...rest]);
                    for (const way of joined) found.push(way);
                }
            }
            memo.set(start, found);
        }
        return memo.get(start);
    }

    const sentences = waysFrom(0).map((pieces) => pieces.join(" "));
    return sentences;
}

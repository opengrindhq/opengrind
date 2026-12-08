function wordBreak(s, wordDict) {
    const words = new Set(wordDict);
    const memo = new Map();

    // Every way to cut the rest of s from this position, each as a list of pieces.
    function fromIndex(start) {
        if (memo.has(start)) return memo.get(start);
        const found = [];
        if (start === s.length) {
            found.push([]);
        } else {
            for (let end = start + 1; end <= s.length; end++) {
                const piece = s.slice(start, end);
                if (words.has(piece)) {
                    for (const rest of fromIndex(end)) {
                        found.push([piece, ...rest]);
                    }
                }
            }
        }
        memo.set(start, found);
        return found;
    }

    return fromIndex(0).map((pieces) => pieces.join(" "));
}

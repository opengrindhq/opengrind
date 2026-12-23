function wordBreak(s, wordDict) {
    const words = new Set(wordDict);
    const results = [];

    // pieces is a copy for each call, so nothing has to be undone.
    function go(start, pieces) {
        if (start === s.length) {
            results.push(pieces.join(" "));
            return;
        }
        for (let end = start + 1; end <= s.length; end++) {
            const piece = s.slice(start, end);
            if (words.has(piece)) {
                go(end, [...pieces, piece]);
            }
        }
    }

    go(0, []);
    return results;
}

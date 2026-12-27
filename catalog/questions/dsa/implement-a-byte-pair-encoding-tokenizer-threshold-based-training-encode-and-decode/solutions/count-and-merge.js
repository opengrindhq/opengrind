/**
 * @param {string} text
 * @param {number} threshold
 * @return {number[]}
 */
function bpeEncode(text, threshold) {
    const chars = [...new Set(text)].sort();
    const ids = new Map();
    chars.forEach((c, i) => ids.set(c, i));
    let tokens = [...text].map((c) => ids.get(c));
    let largestId = chars.length - 1;
    while (true) {
        const counts = new Map();
        const first = new Map();
        for (let start = 0; start + 1 < tokens.length; start++) {
            const pair = tokens[start] * 1000000 + tokens[start + 1];
            counts.set(pair, (counts.get(pair) || 0) + 1);
            if (!first.has(pair)) first.set(pair, start);
        }
        if (counts.size === 0) break;
        let best = 0;
        for (const c of counts.values()) best = Math.max(best, c);
        if (best < threshold) break;
        let bestPair = -1;
        let bestFirst = Infinity;
        for (const [pair, c] of counts) {
            if (c === best && first.get(pair) < bestFirst) {
                bestFirst = first.get(pair);
                bestPair = pair;
            }
        }
        const a = Math.floor(bestPair / 1000000);
        const b = bestPair % 1000000;
        largestId++;
        const merged = [];
        let i = 0;
        while (i < tokens.length) {
            if (i + 1 < tokens.length && tokens[i] === a && tokens[i + 1] === b) {
                merged.push(largestId);
                i += 2;
            } else {
                merged.push(tokens[i]);
                i++;
            }
        }
        tokens = merged;
    }
    return tokens;
}

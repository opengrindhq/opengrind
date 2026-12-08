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
    let nextId = chars.length;
    while (true) {
        const counts = new Map();
        const first = new Map();
        for (let i = 0; i + 1 < tokens.length; i++) {
            const key = tokens[i] * 1000000 + tokens[i + 1];
            counts.set(key, (counts.get(key) || 0) + 1);
            if (!first.has(key)) first.set(key, i);
        }
        if (counts.size === 0) break;
        let best = 0;
        for (const c of counts.values()) best = Math.max(best, c);
        if (best < threshold) break;
        let bestKey = -1;
        let bestFirst = Infinity;
        for (const [key, c] of counts) {
            if (c === best && first.get(key) < bestFirst) {
                bestFirst = first.get(key);
                bestKey = key;
            }
        }
        const a = Math.floor(bestKey / 1000000);
        const b = bestKey % 1000000;
        const merged = [];
        let i = 0;
        while (i < tokens.length) {
            if (i + 1 < tokens.length && tokens[i] === a && tokens[i + 1] === b) {
                merged.push(nextId);
                i += 2;
            } else {
                merged.push(tokens[i]);
                i++;
            }
        }
        tokens = merged;
        nextId++;
    }
    return tokens;
}

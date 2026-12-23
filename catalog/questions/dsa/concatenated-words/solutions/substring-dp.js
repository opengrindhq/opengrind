/**
 * @param {string[]} words
 * @return {string[]}
 */
function findAllConcatenatedWordsInADict(words) {
    const byLength = [...words].sort((a, b) => a.length - b.length);
    const shorter = new Set();
    const result = [];
    for (const w of byLength) {
        const reach = [true];  // reach[i]: the first i letters split into words already in the set
        for (let end = 1; end <= w.length; end++) {
            let found = false;
            for (let start = 0; start < end; start++) {
                const piece = w.slice(start, end);
                if (reach[start] && shorter.has(piece)) {
                    found = true;
                    break;
                }
            }
            reach.push(found);
        }
        if (reach[w.length]) result.push(w);
        shorter.add(w);  // only now, so w is never its own piece
    }
    return result;
}

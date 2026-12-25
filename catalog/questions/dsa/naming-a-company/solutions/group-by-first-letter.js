/**
 * @param {string[]} ideas
 * @return {number}
 */
function distinctNames(ideas) {
    // Group the ideas by first letter; each group holds the tails (the rest of each word).
    const groups = Array.from({ length: 26 }, () => new Set());
    for (const word of ideas) {
        groups[word.charCodeAt(0) - 97].add(word.slice(1));
    }
    let total = 0;
    for (let a = 0; a < 26; a++) {
        for (let b = 0; b < 26; b++) {
            if (a === b || groups[a].size === 0 || groups[b].size === 0) {
                continue;
            }
            // A tail in both groups turns its word into a listed word, so it is not free.
            let shared = 0;
            for (const tail of groups[a]) {
                if (groups[b].has(tail)) {
                    shared++;
                }
            }
            const freeA = groups[a].size - shared;
            const freeB = groups[b].size - shared;
            const count = freeA * freeB;
            total += count;
        }
    }
    return total;
}

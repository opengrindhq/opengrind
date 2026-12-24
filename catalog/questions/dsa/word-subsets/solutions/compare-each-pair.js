/**
 * @param {string[]} words1
 * @param {string[]} words2
 * @return {string[]}
 */
function wordSubsets(words1, words2) {
    const count = (word) => {
        const counts = new Map();
        for (const ch of word) counts.set(ch, (counts.get(ch) || 0) + 1);
        return counts;
    };
    const out = [];
    for (const a of words1) {
        const have = count(a); // letter -> how many copies a has
        let ok = true;
        for (const b of words2) {
            for (const [letter, asks] of count(b)) {
                const has = have.get(letter) || 0;
                if (has < asks) {
                    ok = false; // b is not a part of a
                    break;
                }
            }
            if (!ok) break;
        }
        if (ok) out.push(a);
    }
    return out;
}

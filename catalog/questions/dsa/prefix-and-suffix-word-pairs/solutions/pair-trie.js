/**
 * @param {string[]} words
 * @return {number}
 */
function countPrefixSuffixPairs(words) {
    // Each node holds the earlier words that stop there, and its children keyed by a pair of letters.
    const root = { next: new Map(), ends: 0 };
    let total = 0;
    for (const word of words) {
        const n = word.length;
        let node = root;
        for (let k = 0; k < n; k++) {
            const front = word[k], back = word[n - 1 - k];
            const key = front + back;
            const isNew = !node.next.has(key);
            if (isNew) node.next.set(key, { next: new Map(), ends: 0 });
            node = node.next.get(key);
            // Each earlier word that stops here is both the start and the end of this word.
            const ends = node.ends;
            total += ends;
        }
        node.ends++;
    }
    return total;
}

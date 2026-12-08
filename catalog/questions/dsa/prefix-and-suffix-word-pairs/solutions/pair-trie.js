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
            const key = word[k] + word[n - 1 - k];
            if (!node.next.has(key)) node.next.set(key, { next: new Map(), ends: 0 });
            node = node.next.get(key);
            total += node.ends;
        }
        node.ends++;
    }
    return total;
}

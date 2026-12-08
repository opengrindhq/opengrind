/**
 * @param {string[]} dictionary
 * @param {string} query
 * @return {string[]}
 */
function spellChecker(dictionary, query) {
    const known = new Set(dictionary);
    if (known.has(query)) return [];
    const edges = [new Map()];
    const words = [[]];
    for (const word of dictionary) {
        let node = 0;
        for (const ch of word) {
            if (!edges[node].has(ch)) {
                edges[node].set(ch, edges.length);
                edges.push(new Map());
                words.push([]);
            }
            node = edges[node].get(ch);
            words[node].push(word);
        }
    }
    let node = 0;
    for (const ch of query) {
        if (!edges[node].has(ch)) break;
        node = edges[node].get(ch);
    }
    if (node === 0) return [];
    return words[node];
}

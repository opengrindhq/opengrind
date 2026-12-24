/**
 * @param {string[]} dictionary
 * @param {string} sentence
 * @return {string}
 */
function replaceWords(dictionary, sentence) {
    // Each node is a map of child letters. '$' marks a node where a root ends, and holds that root.
    const trie = new Map();
    for (const root of dictionary) {
        let node = trie;
        for (const ch of root) {
            const isNew = !node.has(ch);
            if (isNew) node.set(ch, new Map());
            node = node.get(ch);
        }
        node.set('$', root);
    }

    const words = sentence.split(' ');
    const out = [];
    for (const word of words) {
        let replacement = word;
        let node = trie;
        for (const ch of word) {
            const child = node.get(ch);
            if (child === undefined) break;
            node = child;
            if (node.has('$')) {
                replacement = node.get('$');
                break;
            }
        }
        out.push(replacement);
    }
    return out.join(' ');
}

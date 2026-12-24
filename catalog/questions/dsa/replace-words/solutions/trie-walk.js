/**
 * @param {string[]} dictionary
 * @param {string} sentence
 * @return {string}
 */
function replaceWords(dictionary, sentence) {
    // Each node is a map of child letters. '$' marks a node where a root ends.
    const trie = new Map();
    for (const root of dictionary) {
        let end = trie;
        for (const ch of root) {
            const isNew = !end.has(ch);
            if (isNew) end.set(ch, new Map());
            end = end.get(ch);
        }
        end.set('$', true);
    }

    const words = sentence.split(' ');
    const out = [];
    for (const word of words) {
        let replacement = word;
        let node = trie;
        for (let i = 0; i < word.length; i++) {
            const child = node.get(word[i]);
            if (child === undefined) break;
            node = child;
            if (node.has('$')) {
                replacement = word.slice(0, i + 1);
                break;
            }
        }
        out.push(replacement);
    }
    return out.join(' ');
}

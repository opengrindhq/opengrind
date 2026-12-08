/**
 * @param {string[]} dictionary
 * @param {string} sentence
 * @return {string}
 */
function replaceWords(dictionary, sentence) {
    const child = [new Map()];
    const rootEnd = [false];
    for (const root of dictionary) {
        let node = 0;
        for (const ch of root) {
            if (!child[node].has(ch)) {
                child[node].set(ch, child.length);
                child.push(new Map());
                rootEnd.push(false);
            }
            node = child[node].get(ch);
        }
        rootEnd[node] = true;
    }

    return sentence.split(' ').map((word) => {
        let node = 0;
        for (let i = 0; i < word.length; i++) {
            const next = child[node].get(word[i]);
            if (next === undefined) break;
            node = next;
            if (rootEnd[node]) return word.slice(0, i + 1);
        }
        return word;
    }).join(' ');
}

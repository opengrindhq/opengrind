/**
 * @param {string[]} dictionary
 * @param {string} query
 * @return {string[]}
 */
function spellChecker(dictionary, query) {
    if (dictionary.includes(query)) return [];
    for (let length = query.length; length > 0; length--) {
        const prefix = query.slice(0, length);
        const found = [];
        for (const word of dictionary) {
            const matches = word.startsWith(prefix);
            if (matches) found.push(word);
        }
        if (found.length > 0) return found;
    }
    return [];
}

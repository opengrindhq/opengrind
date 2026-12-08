/**
 * @param {string[]} words
 * @param {string} order
 * @return {boolean}
 */
function isAlienSorted(words, order) {
    const position = {};
    for (let i = 0; i < order.length; i++) {
        position[order[i]] = i;
    }
    for (let w = 0; w + 1 < words.length; w++) {
        const a = words[w], b = words[w + 1];
        let decided = false;
        for (let k = 0; k < Math.min(a.length, b.length); k++) {
            const x = position[a[k]], y = position[b[k]];
            if (x !== y) {
                if (x > y) return false;
                decided = true;
                break;
            }
        }
        // No difference inside the shorter word: the longer one must not come first.
        if (!decided && a.length > b.length) return false;
    }
    return true;
}

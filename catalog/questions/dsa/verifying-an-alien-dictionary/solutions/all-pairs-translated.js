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
    // Goes place by place. A shorter prefix comes first.
    const comesAfter = (p, q) => {
        for (let k = 0; k < Math.min(p.length, q.length); k++) {
            if (p[k] !== q[k]) return p[k] > q[k];
        }
        return p.length > q.length;
    };
    const keys = words.map((word) => [...word].map((ch) => position[ch]));
    for (let i = 0; i < keys.length; i++) {
        for (let j = i + 1; j < keys.length; j++) {
            if (comesAfter(keys[i], keys[j])) return false;
        }
    }
    return true;
}

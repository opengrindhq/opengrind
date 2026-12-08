/**
 * @param {string} word
 * @param {number} k
 * @return {number}
 */
function minimumTimeToInitialState(word, k) {
    const n = word.length;
    for (let t = 1; ; t++) {
        const shift = t * k;
        if (shift >= n || word.slice(shift) === word.slice(0, n - shift)) {
            return t;
        }
    }
}

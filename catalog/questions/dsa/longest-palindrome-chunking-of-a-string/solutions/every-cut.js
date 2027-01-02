/**
 * @param {string} text
 * @return {number}
 */
function longestDecomposition(text) {
    function mostPieces(rest) {
        if (rest.length === 0) {
            return 0;
        }
        let best = 1;  // keep the rest whole
        for (let size = 1; size <= Math.floor(rest.length / 2); size++) {
            const first = rest.slice(0, size);
            const last = rest.slice(rest.length - size);
            if (first === last) {
                const middle = rest.slice(size, rest.length - size);
                const inside = mostPieces(middle);
                const pieces = inside + 2;
                best = Math.max(best, pieces);
            }
        }
        return best;
    }

    return mostPieces(text);
}

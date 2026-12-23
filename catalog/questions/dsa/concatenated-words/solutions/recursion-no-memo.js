/**
 * @param {string[]} words
 * @return {string[]}
 */
function findAllConcatenatedWordsInADict(words) {
    const pool = new Set(words);

    // Can rest be cut into listed words, none of them whole itself?
    function canBuild(rest, whole) {
        if (rest === "") return true;
        for (let end = 1; end <= rest.length; end++) {
            const piece = rest.slice(0, end);
            if (piece !== whole && pool.has(piece) && canBuild(rest.slice(end), whole)) {
                return true;
            }
        }
        return false;
    }

    return words.filter((w) => canBuild(w, w));
}

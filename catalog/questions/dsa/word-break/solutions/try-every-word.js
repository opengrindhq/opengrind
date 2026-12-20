/**
 * @param {string} s
 * @param {string[]} wordDict
 * @return {boolean}
 */
function wordBreak(s, wordDict) {
    // Can the letters from start to the end be cut into words?
    function canSplit(start) {
        if (start === s.length) {
            return true;  // nothing is left: the cut is finished
        }
        for (const word of wordDict) {
            if (s.startsWith(word, start) && canSplit(start + word.length)) {
                return true;
            }
        }
        return false;
    }
    return canSplit(0);
}

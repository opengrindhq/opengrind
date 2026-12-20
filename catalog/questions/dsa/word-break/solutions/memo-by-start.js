/**
 * @param {string} s
 * @param {string[]} wordDict
 * @return {boolean}
 */
function wordBreak(s, wordDict) {
    const known = new Map();  // start -> can the letters from start to the end be cut? False answers are kept too
    function canSplit(start) {
        if (start === s.length) {
            return true;  // nothing is left: the cut is finished
        }
        if (!known.has(start)) {
            let found = false;
            for (const word of wordDict) {
                if (s.startsWith(word, start) && canSplit(start + word.length)) {
                    found = true;
                    break;
                }
            }
            known.set(start, found);
        }
        return known.get(start);
    }
    return canSplit(0);
}

/**
 * @param {string} s
 * @return {boolean}
 */
function isValid(s) {
    const closerToOpener = { ")": "(", "]": "[", "}": "{" };
    const pile = [];
    for (const c of s) {
        if (c in closerToOpener) {
            const opener = closerToOpener[c];
            if (pile.length === 0 || pile[pile.length - 1] !== opener) {
                return false;
            }
            pile.pop();
        } else {
            pile.push(c);
        }
    }
    return pile.length === 0;
}

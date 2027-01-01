/**
 * @param {number} n
 * @return {boolean}
 */
function isFascinating(n) {
    const doubled = 2 * n;
    const tripled = 3 * n;
    const joined = `${n}${doubled}${tripled}`;
    if (joined.length !== 9) {
        return false;
    }
    for (let digit = 1; digit <= 9; digit++) {
        let count = 0;
        for (const character of joined) {
            if (character === String(digit)) {
                count++;
            }
        }
        if (count !== 1) {
            return false;
        }
    }
    return true;
}

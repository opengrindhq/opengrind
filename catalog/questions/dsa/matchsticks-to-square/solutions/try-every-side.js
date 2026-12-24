/**
 * @param {number[]} matchsticks
 * @return {boolean}
 */
function makesquare(matchsticks) {
    const total = matchsticks.reduce((a, b) => a + b, 0);
    if (total % 4 !== 0) {
        return false;
    }
    const side = total / 4;
    const sides = [0, 0, 0, 0];

    function place(i) {
        if (i === matchsticks.length) {
            return sides.every((length) => length === side);
        }
        for (let k = 0; k < 4; k++) {
            sides[k] += matchsticks[i];
            if (place(i + 1)) {
                return true;
            }
            sides[k] -= matchsticks[i];
        }
        return false;
    }

    return place(0);
}

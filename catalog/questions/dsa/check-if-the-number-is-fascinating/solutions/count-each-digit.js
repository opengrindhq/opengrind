/**
 * @param {number} n
 * @return {boolean}
 */
function isFascinating(n) {
    let joined = "";
    for (let times = 1; times <= 3; times++) {
        const multiple = times * n;
        joined += String(multiple);
    }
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

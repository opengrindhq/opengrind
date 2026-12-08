/**
 * @param {string} num
 * @return {boolean}
 */
function digitCount(num) {
    const counts = new Array(10).fill(0);
    for (const ch of num) {
        counts[Number(ch)] += 1;
    }
    for (let i = 0; i < num.length; i++) {
        if (counts[i] !== Number(num[i])) {
            return false;
        }
    }
    return true;
}

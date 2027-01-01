/**
 * @param {string} num
 * @return {boolean}
 */
function digitCount(num) {
    const counts = new Array(10).fill(0);
    for (const ch of num) {
        const digit = Number(ch);
        counts[digit] += 1;
    }
    for (let i = 0; i < num.length; i++) {
        const need = Number(num[i]);
        const count = counts[i];
        if (count !== need) {
            return false;
        }
    }
    return true;
}

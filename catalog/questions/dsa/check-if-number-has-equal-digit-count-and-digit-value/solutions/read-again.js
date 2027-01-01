/**
 * @param {string} num
 * @return {boolean}
 */
function digitCount(num) {
    for (let i = 0; i < num.length; i++) {
        const need = Number(num[i]);
        let count = 0;
        for (const ch of num) {
            if (Number(ch) === i) {
                count += 1;
            }
        }
        if (count !== need) {
            return false;
        }
    }
    return true;
}

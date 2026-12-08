/**
 * @param {number} n
 * @return {boolean}
 */
function reorderedPowerOf2(n) {
    function digitCounts(value) {
        const counts = new Array(10).fill(0);
        while (value > 0) {
            counts[value % 10]++;
            value = Math.floor(value / 10);
        }
        return counts;
    }
    const wanted = digitCounts(n);
    for (let exponent = 0; exponent < 40; exponent++) {
        const counts = digitCounts(2 ** exponent);
        if (counts.every((count, digit) => count === wanted[digit])) return true;
    }
    return false;
}

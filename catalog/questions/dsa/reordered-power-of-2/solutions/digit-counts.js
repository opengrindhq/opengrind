/**
 * @param {number} n
 * @return {boolean}
 */
function reorderedPowerOf2(n) {
    const wanted = digitCounts(n);
    for (let exponent = 0; exponent < 40; exponent++) {
        const power = 2 ** exponent; // 1 << exponent would overflow 32 bits
        const counts = digitCounts(power);
        if (counts.every((count, digit) => count === wanted[digit])) return true;
    }
    return false;
}

function digitCounts(value) {
    const counts = new Array(10).fill(0);
    while (value > 0) {
        const digit = value % 10;
        counts[digit]++;
        value = Math.floor(value / 10);
    }
    return counts;
}

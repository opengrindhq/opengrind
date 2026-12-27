/**
 * @param {number} num
 * @return {number}
 */
function maxDiff(num) {
    const s = String(num);
    let high = s, low = s;
    // Largest: the first digit that is not 9 becomes 9, everywhere it appears.
    for (let i = 0; i < s.length; i++) {
        const up = s[i];
        if (up !== '9') {
            high = s.split(up).join('9');
            break;
        }
    }
    // Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
    for (let j = 0; j < s.length; j++) {
        const down = s[j];
        if (j === 0 && down !== '1') {
            low = s.split(down).join('1');
            break;
        }
        if (down !== '0' && down !== '1') {
            low = s.split(down).join('0');
            break;
        }
    }
    const gap = Number(high) - Number(low);
    return gap;
}

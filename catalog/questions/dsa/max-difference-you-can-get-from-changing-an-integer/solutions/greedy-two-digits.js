/**
 * @param {number} num
 * @return {number}
 */
function maxDiff(num) {
    const s = String(num);
    // Largest: the first digit that is not 9 becomes 9, everywhere it appears.
    const t = [...s].find((c) => c !== '9');
    const high = t === undefined ? s : s.split(t).join('9');
    // Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
    let low;
    if (s[0] !== '1') {
        low = s.split(s[0]).join('1');
    } else {
        const u = [...s].find((c) => c !== '0' && c !== '1');
        low = u === undefined ? s : s.split(u).join('0');
    }
    return Number(high) - Number(low);
}

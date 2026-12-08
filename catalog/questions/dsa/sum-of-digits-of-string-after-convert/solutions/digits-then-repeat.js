/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function getLucky(s, k) {
    let digits = "";
    for (const c of s) digits += String(c.charCodeAt(0) - 96);
    let total = 0;
    for (const d of digits) total += Number(d);
    for (let pass = 1; pass < k; pass++) {
        let next = 0;
        for (let v = total; v > 0; v = Math.floor(v / 10)) next += v % 10;
        total = next;
    }
    return total;
}

/**
 * @param {number} n
 * @return {number}
 */
function rotatedDigits(n) {
    let count = 0;
    for (let x = 1; x <= n; x++) {
        let valid = true, changed = false;
        for (let v = x; v > 0; v = Math.floor(v / 10)) {
            const d = v % 10;
            if (d === 3 || d === 4 || d === 7) {
                valid = false;
                break;
            }
            if (d === 2 || d === 5 || d === 6 || d === 9) changed = true;
        }
        if (valid && changed) count++;
    }
    return count;
}

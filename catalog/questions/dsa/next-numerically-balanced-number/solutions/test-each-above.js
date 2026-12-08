/**
 * @param {number} n
 * @return {number}
 */
function nextBalancedNumber(n) {
    for (let x = n + 1;; x++) {
        const count = new Array(10).fill(0);
        for (let y = x; y > 0; y = Math.floor(y / 10)) count[y % 10]++;
        let ok = true;
        for (let d = 0; d < 10; d++) {
            if (count[d] !== 0 && count[d] !== d) {
                ok = false;
                break;
            }
        }
        if (ok) return x;
    }
}

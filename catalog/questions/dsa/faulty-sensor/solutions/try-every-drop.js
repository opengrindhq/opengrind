/**
 * @param {number[]} sensor1
 * @param {number[]} sensor2
 * @return {number}
 */
function faultySensor(sensor1, sensor2) {
    function canBeFaulty(a, b) {
        // a's last reading can be anything, so only the first m are compared.
        const m = a.length - 1;
        for (let k = 0; k <= m; k++) {
            // Drop b[k] and compare what is left with a.
            let x = 0;
            while (x < m) {
                const kept = x < k ? b[x] : b[x + 1];
                if (a[x] !== kept) break;
                x++;
            }
            const works = x === m;
            if (works) return true;
        }
        return false;
    }

    const one = canBeFaulty(sensor1, sensor2);
    const two = canBeFaulty(sensor2, sensor1);
    if (one && !two) return 1;
    if (two && !one) return 2;
    return -1;
}

/**
 * @param {number[]} sensor1
 * @param {number[]} sensor2
 * @return {number}
 */
function faultySensor(sensor1, sensor2) {
    function canBeFaulty(a, b) {
        const n = a.length;
        // The latest place a could have dropped a reading: where the lists first differ.
        let first = n;
        for (let i = 0; i < n; i++) {
            const x = a[i], y = b[i];
            if (x !== y) {
                first = i;
                break;
            }
        }
        // The earliest place: a[j] === b[j + 1] for every j from t to n - 2.
        let t = n - 1;
        while (t > 0) {
            const j = t - 1;
            const p = a[j], q = b[t];
            if (p !== q) break;
            t = j;
        }
        const fits = t <= first;
        return fits;
    }

    const one = canBeFaulty(sensor1, sensor2);
    const two = canBeFaulty(sensor2, sensor1);
    if (one && !two) return 1;
    if (two && !one) return 2;
    return -1;
}

/**
 * @param {number[]} sensor1
 * @param {number[]} sensor2
 * @return {number}
 */
function faultySensor(sensor1, sensor2) {
    function canBeFaulty(a, b) {
        const n = a.length;
        let first = n;
        for (let i = 0; i < n; i++) {
            if (a[i] !== b[i]) {
                first = i;
                break;
            }
        }
        let t = n - 1;
        while (t > 0 && a[t - 1] === b[t]) t--;
        return t <= first;
    }

    const one = canBeFaulty(sensor1, sensor2);
    const two = canBeFaulty(sensor2, sensor1);
    if (one && !two) return 1;
    if (two && !one) return 2;
    return -1;
}

/**
 * @param {number} lo
 * @param {number} hi
 * @param {number} k
 * @return {number}
 */
function getKth(lo, hi, k) {
    const power = (x) => {
        let steps = 0;
        while (x !== 1) {
            x = x % 2 === 0 ? x / 2 : 3 * x + 1;
            steps++;
        }
        return steps;
    };

    const items = [];  // [power, number]
    for (let x = lo; x <= hi; x++) {
        const steps = power(x);
        items.push([steps, x]);
    }
    items.sort((a, b) => a[0] - b[0] || a[1] - b[1]);  // by power, then by number
    return items[k - 1][1];
}

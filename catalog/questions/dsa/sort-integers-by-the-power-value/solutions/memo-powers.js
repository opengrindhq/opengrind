/**
 * @param {number} lo
 * @param {number} hi
 * @param {number} k
 * @return {number}
 */
function getKth(lo, hi, k) {
    const memo = new Map([[1, 0]]);  // the power of each number seen so far

    // Walk forward until a number with a known power, then fill the path back in.
    const power = (x) => {
        const path = [];
        while (!memo.has(x)) {
            path.push(x);
            x = x % 2 === 0 ? x / 2 : 3 * x + 1;
        }
        let steps = memo.get(x);
        for (let i = path.length - 1; i >= 0; i--) {
            const y = path[i];
            steps++;
            memo.set(y, steps);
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

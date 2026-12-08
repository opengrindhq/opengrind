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
            steps++;
            memo.set(path[i], steps);
        }
        return steps;
    };

    const values = [];
    for (let x = lo; x <= hi; x++) values.push(x);
    values.sort((a, b) => power(a) - power(b) || a - b);
    return values[k - 1];
}

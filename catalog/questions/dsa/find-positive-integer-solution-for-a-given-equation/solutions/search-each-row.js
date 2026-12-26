/**
 * @param {CustomFunction} fn
 * @param {number} z
 * @return {number[][]}
 */
function findSolution(fn, z) {
    const answers = [];
    for (let x = 1; x <= 1000; x++) {
        let low = 1, high = 1000;
        while (low <= high) {
            const mid = Math.floor((low + high) / 2);
            const value = fn.f(x, mid);
            if (value < z) {
                low = mid + 1;
            } else if (value > z) {
                high = mid - 1;
            } else {
                answers.push([x, mid]);
                break;
            }
        }
    }
    return answers;
}

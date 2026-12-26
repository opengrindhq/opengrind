/**
 * @param {CustomFunction} fn
 * @param {number} z
 * @return {number[][]}
 */
function findSolution(fn, z) {
    const answers = [];
    for (let x = 1; x <= 1000; x++) {
        for (let y = 1; y <= 1000; y++) {
            if (fn.f(x, y) === z) answers.push([x, y]);
        }
    }
    return answers;
}

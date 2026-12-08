/**
 * @param {CustomFunction} fn
 * @param {number} z
 * @return {number[][]}
 */
function findSolution(fn, z) {
    const answers = [];
    let x = 1, y = 1000;
    while (x <= 1000 && y >= 1) {
        const value = fn.f(x, y);
        if (value < z) {
            x++;
        } else if (value > z) {
            y--;
        } else {
            answers.push([x, y]);
            x++;
            y--;
        }
    }
    return answers;
}

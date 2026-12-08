/**
 * @param {number} m
 * @param {number} n
 * @param {number[]} horizontalCut
 * @param {number[]} verticalCut
 * @return {number}
 */
function minimumCost(m, n, horizontalCut, verticalCut) {
    const horizontal = [...horizontalCut].sort((a, b) => b - a);
    const vertical = [...verticalCut].sort((a, b) => b - a);
    let i = 0;
    let j = 0;
    let rows = 1;
    let cols = 1;
    let total = 0;
    while (i < horizontal.length || j < vertical.length) {
        if (j === vertical.length || (i < horizontal.length && horizontal[i] >= vertical[j])) {
            total += horizontal[i] * cols;
            rows++;
            i++;
        } else {
            total += vertical[j] * rows;
            cols++;
            j++;
        }
    }
    return total;
}

/**
 * @param {number[][]} grid
 * @param {number[]} limits
 * @param {number} k
 * @return {number}
 */
function maxSum(grid, limits, k) {
    const offers = [];
    grid.forEach((row, i) => {
        const best = [...row].sort((a, b) => b - a);
        for (let j = 0; j < limits[i]; j++) offers.push(best[j]);
    });
    offers.sort((a, b) => b - a);
    let total = 0;
    for (let j = 0; j < k; j++) total += offers[j];
    return total;
}

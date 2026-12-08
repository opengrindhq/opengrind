/**
 * @param {number[]} arr
 * @return {number[][]}
 */
function minimumAbsDifference(arr) {
    const values = [...arr].sort((a, b) => a - b);
    let best = Infinity;
    for (let i = 0; i + 1 < values.length; i++) {
        best = Math.min(best, values[i + 1] - values[i]);
    }
    const result = [];
    for (let i = 0; i + 1 < values.length; i++) {
        if (values[i + 1] - values[i] === best) result.push([values[i], values[i + 1]]);
    }
    return result;
}

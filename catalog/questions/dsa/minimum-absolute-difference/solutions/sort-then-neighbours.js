/**
 * @param {number[]} arr
 * @return {number[][]}
 */
function minimumAbsDifference(arr) {
    const values = [...arr].sort((a, b) => a - b);
    let best = values[1] - values[0];
    for (let i = 0; i < values.length - 1; i++) {
        const gap = values[i + 1] - values[i];
        best = Math.min(best, gap);
    }
    // A second walk, once the smallest gap is known.
    const pairs = [];
    for (let i = 0; i < values.length - 1; i++) {
        const gap = values[i + 1] - values[i];
        if (gap === best) pairs.push([values[i], values[i + 1]]);
    }
    return pairs;
}

/**
 * @param {number[]} arr
 * @return {number[][]}
 */
function minimumAbsDifference(arr) {
    const values = [...arr].sort((a, b) => a - b);
    let best = values[1] - values[0];
    for (let i = 0; i < values.length - 1; i++) {
        const low = values[i];
        const high = values[i + 1];
        const gap = high - low;
        best = Math.min(best, gap);
    }
    // A second walk, once the smallest gap is known.
    const pairs = [];
    for (let i = 0; i < values.length - 1; i++) {
        const low = values[i];
        const high = values[i + 1];
        const gap = high - low;
        if (gap === best) pairs.push([low, high]);
    }
    return pairs;
}

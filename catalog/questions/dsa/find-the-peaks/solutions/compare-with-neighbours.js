/**
 * @param {number[]} mountain
 * @return {number[]}
 */
function findPeaks(mountain) {
    const peaks = [];
    for (let i = 1; i + 1 < mountain.length; i++) {  // the two ends never count
        const before = mountain[i - 1], value = mountain[i], after = mountain[i + 1];
        if (value > before && value > after) {
            peaks.push(i);
        }
    }
    return peaks;
}

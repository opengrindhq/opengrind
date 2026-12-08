/**
 * @param {number[]} mountain
 * @return {number[]}
 */
function findPeaks(mountain) {
    const peaks = [];
    for (let i = 1; i + 1 < mountain.length; i++) {
        if (mountain[i] > mountain[i - 1] && mountain[i] > mountain[i + 1]) {
            peaks.push(i);
        }
    }
    return peaks;
}

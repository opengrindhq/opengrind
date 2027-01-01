/**
 * @param {number[]} mountain
 * @return {number[]}
 */
function findPeaks(mountain) {
    // First pass: keep the positions taller than the one before.
    const rises = [];
    for (let i = 1; i + 1 < mountain.length; i++) {
        const before = mountain[i - 1], value = mountain[i];
        if (value > before) {
            rises.push(i);
        }
    }
    // Second pass: of those, keep the ones taller than the one after.
    const peaks = [];
    for (const kept of rises) {
        const height = mountain[kept], after = mountain[kept + 1];
        if (height > after) {
            peaks.push(kept);
        }
    }
    return peaks;
}

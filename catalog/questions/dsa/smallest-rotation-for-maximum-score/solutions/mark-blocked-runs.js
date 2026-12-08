/**
 * @param {number[]} nums
 * @return {number}
 */
function bestRotation(nums) {
    const n = nums.length;
    const marks = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        const value = nums[i];
        if (value === 0) continue;
        const start = (i - value + 1 + n) % n;
        if (start <= i) {
            marks[start]++;
            marks[i + 1]--;
        } else {
            marks[start]++;
            marks[n]--;
            marks[0]++;
            marks[i + 1]--;
        }
    }
    let spoiled = 0, bestK = 0, fewest = Infinity;
    for (let k = 0; k < n; k++) {
        spoiled += marks[k];
        if (spoiled < fewest) {
            fewest = spoiled;
            bestK = k;
        }
    }
    return bestK;
}

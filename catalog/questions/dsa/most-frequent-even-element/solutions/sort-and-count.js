/**
 * @param {number[]} nums
 * @return {number}
 */
function mostFrequentEven(nums) {
    const sortedNums = [...nums].sort((a, b) => a - b);
    let bestVal = -1;
    let bestCount = 0;
    let i = 0;
    const n = sortedNums.length;
    while (i < n) {
        const val = sortedNums[i];
        if (val % 2 !== 0) {
            i++;
            continue;
        }
        let j = i;
        while (j < n && sortedNums[j] === val) {
            j++;
        }
        const count = j - i;
        if (count > bestCount) {
            bestCount = count;
            bestVal = val;
        }
        i = j;
    }
    return bestVal;
}

/**
 * @param {number[]} nums
 * @return {number}
 */
function maxFrequencyElements(nums) {
    const tally = new Map();
    for (const x of nums) tally.set(x, (tally.get(x) || 0) + 1);
    const counts = [...tally.values()];
    const top = Math.max(...counts);
    let total = 0;
    for (const c of counts) {
        if (c === top) total += c;
    }
    return total;
}

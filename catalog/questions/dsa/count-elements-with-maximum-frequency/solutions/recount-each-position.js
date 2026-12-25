/**
 * @param {number[]} nums
 * @return {number}
 */
function maxFrequencyElements(nums) {
    const counts = [];
    for (const v of nums) {
        // Scan the whole list again to count the copies of v.
        let c = 0;
        for (const x of nums) {
            if (x === v) c++;
        }
        counts.push(c);
    }
    const top = Math.max(...counts);
    let total = 0;
    for (const c of counts) {
        if (c === top) total++;
    }
    return total;
}

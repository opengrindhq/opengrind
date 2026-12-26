/**
 * @param {number[]} nums
 * @return {number}
 */
function countElements(nums) {
    let count = 0;
    for (const x of nums) {
        let hasSmaller = false, hasGreater = false;
        for (const y of nums) {
            if (y < x) hasSmaller = true;
            if (y > x) hasGreater = true;
        }
        if (hasSmaller && hasGreater) count++;
    }
    return count;
}

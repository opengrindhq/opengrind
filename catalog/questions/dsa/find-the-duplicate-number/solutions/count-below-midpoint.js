/**
 * @param {number[]} nums
 * @return {number}
 */
function findDuplicate(nums) {
    let low = 1, high = nums.length - 1;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        // Values 1..mid can hold at most mid distinct numbers, so extra copies here mean the repeat is <= mid.
        let at_most_mid = 0;
        for (const x of nums) {
            if (x <= mid) at_most_mid++;
        }
        if (at_most_mid > mid) {
            high = mid;
        } else {
            low = mid + 1;
        }
    }
    return low;
}

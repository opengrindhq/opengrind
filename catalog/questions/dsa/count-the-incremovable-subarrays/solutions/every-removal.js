/**
 * @param {number[]} nums
 * @return {number}
 */
function incremovableSubarrayCount(nums) {
    const n = nums.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        let works = 0;
        for (let j = i; j < n; j++) {
            // Remove nums[i..j], then check that every kept value is above the one before it.
            const kept = nums.slice(0, i).concat(nums.slice(j + 1));
            let rises = true;
            for (let k = 1; k < kept.length; k++) {
                if (kept[k - 1] >= kept[k]) {
                    rises = false;
                    break;
                }
            }
            if (rises) works++;
        }
        total += works;
    }
    return total;
}

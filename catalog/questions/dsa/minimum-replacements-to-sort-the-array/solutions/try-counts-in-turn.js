/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumReplacement(nums) {
    let ops = 0;
    let limit = nums[nums.length - 1];
    for (let i = nums.length - 2; i >= 0; i--) {
        const x = nums[i];
        if (x <= limit) {
            limit = x;
        } else {
            let parts = 1;
            let largest = x;
            while (largest > limit) {
                parts++;
                // Cut x evenly: its largest piece is x / parts, rounded up.
                largest = Math.ceil(x / parts);
            }
            const cuts = parts - 1;
            ops += cuts;
            const smallest = Math.floor(x / parts);
            limit = smallest;
        }
    }
    return ops;
}

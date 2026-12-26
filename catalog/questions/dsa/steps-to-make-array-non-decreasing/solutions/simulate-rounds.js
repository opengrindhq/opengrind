/**
 * @param {number[]} nums
 * @return {number}
 */
function totalSteps(nums) {
    let arr = nums;
    let steps = 0;
    while (true) {
        // An element survives the step unless it is smaller than the element before it in the current array.
        const kept = arr.filter((value, i) => i === 0 || value >= arr[i - 1]);
        if (kept.length === arr.length) return steps;
        arr = kept;
        steps++;
    }
}

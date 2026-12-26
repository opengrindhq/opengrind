/**
 * @param {number[]} nums
 * @return {number}
 */
function totalSteps(nums) {
    const removedIn = new Array(nums.length).fill(0);  // the step in which nums[i] is removed; 0 if it never is
    const stack = [];  // indices of elements a later one may still have to wait for, or be removed by
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        let wait = 0;
        while (stack.length && nums[stack[stack.length - 1]] <= nums[i]) {
            const top = stack.pop();
            wait = Math.max(wait, removedIn[top]);
        }
        if (stack.length) removedIn[i] = wait + 1;
        best = Math.max(best, removedIn[i]);
        stack.push(i);
    }
    return best;
}

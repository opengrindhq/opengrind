function countBowlSubarrays(nums) {
    const n = nums.length;
    const prevTaller = new Array(n).fill(-1);
    const nextTaller = new Array(n).fill(n);
    const stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length && nums[stack[stack.length - 1]] < nums[i]) {
            nextTaller[stack.pop()] = i;
        }
        prevTaller[i] = stack.length ? stack[stack.length - 1] : -1;
        stack.push(i);
    }
    let count = 0;
    for (let m = 0; m < n; m++) {
        if (prevTaller[m] >= 0 && nextTaller[m] < n) count++;
    }
    return count;
}

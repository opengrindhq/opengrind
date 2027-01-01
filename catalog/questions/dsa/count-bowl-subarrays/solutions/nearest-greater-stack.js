function countBowlSubarrays(nums) {
    const n = nums.length;
    const prevTaller = new Array(n).fill(-1); // -1: no taller wall on the left
    const nextTaller = new Array(n).fill(n); // n: no taller wall on the right
    findNearestTaller(nums, prevTaller, nextTaller);
    let count = 0;
    for (let m = 0; m < n; m++) {
        const before = prevTaller[m], after = nextTaller[m];
        if (before >= 0 && after < n) count++;
    }
    return count;
}

function findNearestTaller(nums, left, right) {
    const stack = []; // walls still waiting for a taller wall on their right; the shortest is on top
    for (let i = 0; i < nums.length; i++) {
        while (stack.length && nums[stack[stack.length - 1]] < nums[i]) {
            const wall = stack.pop();
            right[wall] = i;
        }
        const before = stack.length ? stack[stack.length - 1] : -1;
        stack.push(i);
        left[i] = before;
    }
}

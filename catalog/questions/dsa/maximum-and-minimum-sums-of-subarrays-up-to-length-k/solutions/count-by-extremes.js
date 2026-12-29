/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minMaxSubarraySum(nums, k) {
    const n = nums.length;
    const room = k - 1; // a part may hold this many values besides the one we count for

    // Ways to go x steps left and y steps right with x + y <= m.
    const pairs = (m) => (m >= 0 ? ((m + 1) * (m + 2)) / 2 : 0);

    // For each position: how many starts and how many ends keep its value the largest (or smallest).
    // An equal value stops the reach on the left only, so each part belongs to its leftmost one.
    function reach(role) {
        const isMax = role === "largest";
        const starts = new Array(n).fill(0), ends = new Array(n).fill(0);
        let stack = [];
        for (let i = 0; i < n; i++) {
            while (stack.length && (isMax ? nums[stack[stack.length - 1]] < nums[i] : nums[stack[stack.length - 1]] > nums[i])) stack.pop();
            const before = stack.length ? stack[stack.length - 1] : -1;
            stack.push(i);
            const left = i - before;
            starts[i] = left;
        }
        stack = [];
        for (let i = n - 1; i >= 0; i--) {
            while (stack.length && (isMax ? nums[stack[stack.length - 1]] <= nums[i] : nums[stack[stack.length - 1]] >= nums[i])) stack.pop();
            const after = stack.length ? stack[stack.length - 1] : n;
            stack.push(i);
            const right = after - i;
            ends[i] = right;
        }
        return [starts, ends];
    }

    const every = pairs(room);
    let total = 0;
    for (const role of ["largest", "smallest"]) {
        const [starts, ends] = reach(role);
        for (let i = 0; i < n; i++) {
            const value = nums[i], a = starts[i], b = ends[i];
            const tooLeft = pairs(room - a);
            const tooRight = pairs(room - b);
            const both = pairs(room - a - b); // taken away twice, so added back once
            const count = every - tooLeft - tooRight + both;
            const added = value * count;
            total += added;
        }
    }
    return total;
}

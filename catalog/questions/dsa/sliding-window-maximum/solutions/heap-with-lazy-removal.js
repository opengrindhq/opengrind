/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function maxSlidingWindow(nums, k) {
    const heap = []; // positions, the one with the largest value on top

    function push(position) {
        let at = heap.length;
        heap.push(position);
        while (at > 0) {
            const parent = (at - 1) >> 1;
            if (nums[heap[parent]] >= nums[position]) break;
            heap[at] = heap[parent];
            at = parent;
        }
        heap[at] = position;
    }

    function pop() {
        const last = heap.pop();
        if (heap.length === 0) return;
        let at = 0;
        while (2 * at + 1 < heap.length) {
            let child = 2 * at + 1;
            if (child + 1 < heap.length && nums[heap[child + 1]] > nums[heap[child]]) child++;
            if (nums[last] >= nums[heap[child]]) break;
            heap[at] = heap[child];
            at = child;
        }
        heap[at] = last;
    }

    const result = [];
    for (let i = 0; i < nums.length; i++) {
        const start = Math.max(0, i - k + 1); // the window is start..i
        push(i);
        if (i >= k - 1) {
            while (heap[0] < start) pop(); // it has left the window
            const top = heap[0];
            result.push(nums[top]);
        }
    }
    return result;
}

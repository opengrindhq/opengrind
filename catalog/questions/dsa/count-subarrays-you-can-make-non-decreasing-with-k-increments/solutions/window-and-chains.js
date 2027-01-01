function countNonDecreasingSubarrays(nums, k) {
    const n = nums.length;
    // nextGreater[i]: first index after i holding a larger value (n if there is none).
    const nextGreater = new Array(n).fill(n);
    const open = [];
    for (let i = 0; i < n; i++) {
        while (open.length && nums[open[open.length - 1]] < nums[i]) {
            nextGreater[open.pop()] = i;
        }
        open.push(i);
    }
    // chain[i]: the running highs from i to the end, added up.
    const chain = new Array(n + 1).fill(0);
    const prefix = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const stop = nextGreater[i];
        const own = nums[i] * (stop - i); // nums[i] stays the highest until stop
        chain[i] = own + chain[stop];
    }
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

    let total = 0;
    let left = 0;
    // Indices that can still be the highest, values never rising.
    const window = [];
    let head = 0;
    for (let right = 0; right < n; right++) {
        while (window.length > head && nums[window[window.length - 1]] < nums[right]) window.pop();
        window.push(right);
        while (true) {
            while (window[head] < left) head++;
            const peak = window[head];
            const high = nums[peak];
            const before = chain[left] - chain[peak]; // running highs from left up to the peak
            const flat = high * (right - peak + 1); // from the peak on, the high stays the same
            const values = prefix[right + 1] - prefix[left];
            const cost = before + flat - values;
            if (cost <= k) break;
            const gone = left; // left and every later right cost too much
            left = gone + 1;
        }
        const count = right - left + 1; // left and every start after it
        total += count;
    }
    return total;
}

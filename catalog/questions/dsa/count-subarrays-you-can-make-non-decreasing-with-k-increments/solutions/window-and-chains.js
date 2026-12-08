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
    const chain = new Array(n + 1).fill(0);
    const prefix = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        chain[i] = nums[i] * (nextGreater[i] - i) + chain[nextGreater[i]];
    }
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

    let total = 0;
    let left = 0;
    const window = [];
    let head = 0;
    for (let right = 0; right < n; right++) {
        while (window.length > head && nums[window[window.length - 1]] < nums[right]) window.pop();
        window.push(right);
        while (true) {
            while (window[head] < left) head++;
            const peak = window[head];
            const highs = chain[left] - chain[peak] + nums[peak] * (right - peak + 1);
            const cost = highs - (prefix[right + 1] - prefix[left]);
            if (cost <= k) break;
            left++;
        }
        total += right - left + 1;
    }
    return total;
}

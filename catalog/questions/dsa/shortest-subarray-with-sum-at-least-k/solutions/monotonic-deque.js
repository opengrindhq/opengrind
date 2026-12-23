function shortestSubarray(nums, k) {
    const n = nums.length;
    // Running totals. Each stays a whole number well inside the safe range.
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        prefix[i + 1] = prefix[i] + nums[i];
    }
    let best = n + 1;
    // Indexes into prefix, with increasing prefix values. The front is at head, so pops are cheap.
    const candidates = [];
    let head = 0;
    for (let j = 0; j <= n; j++) {
        const total = prefix[j];
        // A run ending here reaches k when the total before it is at most this.
        const limit = total - k;
        while (head < candidates.length && prefix[candidates[head]] <= limit) {
            const length = j - candidates[head];
            best = Math.min(best, length);
            head++;
        }
        while (candidates.length > head && prefix[candidates[candidates.length - 1]] >= total) {
            candidates.pop();
        }
        candidates.push(j);
    }
    return best <= n ? best : -1;
}

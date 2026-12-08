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
        while (head < candidates.length && prefix[j] - prefix[candidates[head]] >= k) {
            best = Math.min(best, j - candidates[head]);
            head++;
        }
        while (candidates.length > head && prefix[candidates[candidates.length - 1]] >= prefix[j]) {
            candidates.pop();
        }
        candidates.push(j);
    }
    return best <= n ? best : -1;
}

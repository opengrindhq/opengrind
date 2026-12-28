function canSplitAfterRemoval(nums) {
    const n = nums.length;
    for (let r = 0; r < n; r++) {
        const kept = nums.slice(0, r).concat(nums.slice(r + 1));
        const sums = []; // sums[i]: the sum of the first i + 1 values kept
        let running = 0;
        for (const value of kept) {
            running += value;
            sums.push(running);
        }
        const rest = running;
        for (let size = 1; size <= n - 2; size++) { // the first part holds this many values
            const first = sums[size - 1];
            const second = rest - first;
            if (first === second) return true;
        }
    }
    return false;
}

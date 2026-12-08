function hasSubsequenceWithSum(nums, k) {
    const reachable = new Array(k + 1).fill(false);
    reachable[0] = true;
    for (const x of nums) {
        for (let s = k; s >= x; s--) {
            if (reachable[s - x]) reachable[s] = true;
        }
    }
    return reachable[k];
}

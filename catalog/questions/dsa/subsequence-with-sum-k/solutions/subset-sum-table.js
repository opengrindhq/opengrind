function hasSubsequenceWithSum(nums, k) {
    const reachable = new Array(k + 1).fill(false);
    reachable[0] = true;
    for (const x of nums) {
        // Go down from k, so each number is used at most once.
        for (let s = k; s >= x; s--) {
            const rest = s - x;
            if (reachable[rest]) reachable[s] = true;
        }
    }
    return reachable[k];
}

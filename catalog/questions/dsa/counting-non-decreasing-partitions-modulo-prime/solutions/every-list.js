function countPartitions(n, k) {
    const MOD = 1000000007;

    function countLists(left, groups, smallest) {
        // The last group takes all that is left.
        if (groups <= 1) return 1;
        let lists = 0;
        // Every later group is at least as big, so `groups` groups of this size must fit.
        for (let size = smallest; size <= Math.floor(left / groups); size++) {
            const rest = left - size;
            const found = countLists(rest, groups - 1, size);
            const soFar = (lists + found) % MOD;
            lists = soFar;
        }
        return lists;
    }

    const result = countLists(n, k, 1);
    return result;
}

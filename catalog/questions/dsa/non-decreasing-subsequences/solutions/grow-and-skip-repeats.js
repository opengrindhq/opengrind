function findSubsequences(nums) {
    const found = [];
    const path = [];

    function extend(start) {
        if (path.length >= 2) {
            found.push(path.slice());
        }
        const tried = new Set();
        for (let i = start; i < nums.length; i++) {
            const value = nums[i];
            if (path.length > 0 && value < path[path.length - 1]) continue;
            if (tried.has(value)) continue;
            tried.add(value);
            path.push(value);
            extend(i + 1);
            path.pop();
        }
    }

    extend(0);
    return found;
}

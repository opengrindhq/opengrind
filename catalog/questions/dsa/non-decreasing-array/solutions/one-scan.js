function checkPossibility(nums) {
    let changed = false;
    const n = nums.length;
    for (let i = 0; i + 1 < n; i++) {
        const left = nums[i];
        const right = nums[i + 1];
        if (left <= right) {
            continue;
        }
        if (changed) {
            return false;
        }
        changed = true;
        // At an end of the list there is no neighbour, so nothing blocks that change.
        const before = i > 0 ? nums[i - 1] : right;
        const after = i + 2 < n ? nums[i + 2] : left;
        const canLower = before <= right;
        const canRaise = after >= left;
        if (!canLower && !canRaise) {
            return false;
        }
    }
    return true;
}

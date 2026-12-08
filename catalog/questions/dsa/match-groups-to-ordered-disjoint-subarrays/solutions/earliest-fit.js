function canChoose(groups, nums) {
    let pos = 0;
    for (const group of groups) {
        let start = -1;
        for (let s = pos; s + group.length <= nums.length && start < 0; s++) {
            let match = true;
            for (let t = 0; t < group.length && match; t++) {
                if (nums[s + t] !== group[t]) match = false;
            }
            if (match) start = s;
        }
        if (start < 0) return false;
        pos = start + group.length;
    }
    return true;
}

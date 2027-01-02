function canChoose(groups, nums) {
    function fits(wanted, start) {
        for (let t = 0; t < wanted.length; t++) {
            if (nums[start + t] !== wanted[t]) return false;
        }
        return true;
    }

    // Can group g and every group after it be placed from index pos on?
    function place(g, pos) {
        if (g === groups.length) return true;
        const group = groups[g];
        for (let start = pos; start + group.length <= nums.length; start++) {
            if (fits(group, start)) {
                const after = start + group.length;  // where the next group may begin
                if (place(g + 1, after)) return true;
            }
        }
        return false;
    }

    return place(0, 0);
}

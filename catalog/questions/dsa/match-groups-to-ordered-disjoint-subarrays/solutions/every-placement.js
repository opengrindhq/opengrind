function canChoose(groups, nums) {
    function fits(group, start) {
        for (let t = 0; t < group.length; t++) {
            if (nums[start + t] !== group[t]) return false;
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
                const rest = place(g + 1, after);
                if (rest) return true;
            }
        }
        return false;
    }

    return place(0, 0);
}

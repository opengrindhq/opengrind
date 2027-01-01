function groupDuplicateIndices(nums) {
    const values = [...new Set(nums)].sort((a, b) => a - b);
    const rows = [];
    for (const value of values) {
        const positions = [];
        for (let i = 0; i < nums.length; i++) {
            if (nums[i] === value) positions.push(i);
        }
        if (positions.length > 1) rows.push([value, ...positions]);
    }
    return rows;
}

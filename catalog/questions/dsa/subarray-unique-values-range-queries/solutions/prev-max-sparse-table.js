function allUniqueInRanges(nums, queries) {
    const n = nums.length;
    const prev = new Array(n);
    const last = new Map();
    for (let i = 0; i < n; i++) {
        prev[i] = last.has(nums[i]) ? last.get(nums[i]) : -1;
        last.set(nums[i], i);
    }
    const table = [prev];
    for (let k = 1; (1 << k) <= n; k++) {
        const half = 1 << (k - 1);
        const row = table[table.length - 1];
        const next = new Array(n - (1 << k) + 1);
        for (let i = 0; i < next.length; i++) next[i] = Math.max(row[i], row[i + half]);
        table.push(next);
    }
    return queries.map(([l, r]) => {
        const len = r - l + 1;
        let j = 0;
        while ((1 << (j + 1)) <= len) j++;
        const top = Math.max(table[j][l], table[j][r - (1 << j) + 1]);
        return top < l;
    });
}

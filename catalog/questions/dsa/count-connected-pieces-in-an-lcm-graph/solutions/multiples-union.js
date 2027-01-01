function countComponents(nums, threshold) {
    const n = nums.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    // firstAt[m]: the first index whose value divides m, or -1 while there is none.
    const firstAt = new Array(threshold + 1).fill(-1);
    for (let i = 0; i < n; i++) {
        const value = nums[i];
        if (value > threshold) continue;
        for (let m = value; m <= threshold; m += value) {
            const first = firstAt[m];
            if (first < 0) {
                firstAt[m] = i;
            } else {
                const rootI = find(i), rootFirst = find(first);
                if (rootI !== rootFirst) parent[rootI] = rootFirst;
            }
        }
    }
    let groups = 0;
    for (let i = 0; i < n; i++) if (find(i) === i) groups++;
    return groups;
}

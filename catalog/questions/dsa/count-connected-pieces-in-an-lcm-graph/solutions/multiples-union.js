function countComponents(nums, threshold) {
    const n = nums.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const firstAt = new Array(threshold + 1).fill(-1);
    for (let i = 0; i < n; i++) {
        const value = nums[i];
        if (value > threshold) continue;
        for (let m = value; m <= threshold; m += value) {
            if (firstAt[m] < 0) {
                firstAt[m] = i;
            } else {
                const a = root(i), b = root(firstAt[m]);
                if (a !== b) parent[a] = b;
            }
        }
    }
    let groups = 0;
    for (let i = 0; i < n; i++) if (root(i) === i) groups++;
    return groups;
}

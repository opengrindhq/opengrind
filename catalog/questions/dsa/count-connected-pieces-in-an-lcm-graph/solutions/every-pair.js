function countComponents(nums, threshold) {
    const gcd = (a, b) => {
        while (b) [a, b] = [b, a % b];
        return a;
    };
    const n = nums.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            // Divide first, so the numbers stay small.
            const common = (nums[i] / gcd(nums[i], nums[j])) * nums[j];
            if (common <= threshold) {
                const rootI = find(i), rootJ = find(j);
                if (rootI !== rootJ) parent[rootI] = rootJ;
            }
        }
    }
    let groups = 0;
    for (let i = 0; i < n; i++) if (find(i) === i) groups++;
    return groups;
}

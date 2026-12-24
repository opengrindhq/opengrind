function largestComponentSize(nums) {
    const n = nums.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    const find = (i) => {
        while (parent[i] !== i) i = parent[i];
        return i;
    };
    const gcd = (a, b) => {
        while (b !== 0) [a, b] = [b, a % b];
        return a;
    };

    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const shared = gcd(nums[i], nums[j]);
            if (shared > 1) {
                const rootI = find(i), rootJ = find(j);
                parent[rootI] = rootJ;
            }
        }
    }

    const sizes = new Array(n).fill(0);
    let best = 0;
    for (let k = 0; k < n; k++) {
        const root = find(k);
        sizes[root]++;
        best = Math.max(best, sizes[root]);
    }
    return best;
}

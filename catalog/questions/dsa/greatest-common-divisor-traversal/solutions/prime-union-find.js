function canTraverseAllPairs(nums) {
    if (nums.length === 1) return true;
    let top = 0;
    for (const v of nums) {
        if (v === 1) return false;
        top = Math.max(top, v);
    }
    const smallest = Array.from({length: top + 1}, (_, i) => i);
    for (let p = 2; p * p <= top; p++) {
        if (smallest[p] === p) {
            for (let m = p * p; m <= top; m += p) {
                if (smallest[m] === m) smallest[m] = p;
            }
        }
    }

    const parent = Array.from({length: top + 1}, (_, i) => i);
    const rootOf = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    for (const v of nums) {
        let x = v;
        while (x > 1) {
            const p = smallest[x];
            parent[rootOf(v)] = rootOf(p);
            while (x % p === 0) x = x / p;
        }
    }

    const root = rootOf(nums[0]);
    return nums.every((v) => rootOf(v) === root);
}

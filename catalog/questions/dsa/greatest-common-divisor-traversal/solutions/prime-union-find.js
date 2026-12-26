function canTraverseAllPairs(nums) {
    if (nums.length === 1) return true;
    let top = 0;
    for (const v of nums) {
        if (v === 1) return false;
        top = Math.max(top, v);
    }
    // The smallest prime of every number up to the largest value.
    const smallest = Array.from({length: top + 1}, (_, i) => i);
    for (let p = 2; p * p <= top; p++) {
        if (smallest[p] === p) {
            for (let m = p * p; m <= top; m += p) {
                if (smallest[m] === m) smallest[m] = p;
            }
        }
    }

    const parent = Array.from({length: top + 1}, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    // Join each value to each of its primes. Values that share a prime meet there, in one group.
    for (const v of nums) {
        let x = v;
        while (x > 1) {
            const p = smallest[x];
            const rootV = find(v), rootP = find(p);
            parent[rootV] = rootP;
            while (x % p === 0) x = x / p;
        }
    }

    const root = find(nums[0]);
    return nums.every((v) => find(v) === root);
}

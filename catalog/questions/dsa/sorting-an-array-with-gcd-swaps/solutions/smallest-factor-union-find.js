/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canSortWithGcdSwaps(nums) {
    const limit = Math.max(...nums) + 1;
    // Smallest prime factor of every number up to the largest value.
    const spf = Array.from({ length: limit }, (_, i) => i);
    for (let i = 2; i * i < limit; i++) {
        if (spf[i] === i) {
            for (let j = i * i; j < limit; j += i) {
                if (spf[j] === j) spf[j] = i;
            }
        }
    }
    const parent = Array.from({ length: limit }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    // Join each value's prime factors into one set. Values that share a factor then share a set.
    for (const v of nums) {
        const first = spf[v];
        let x = v;
        while (x > 1) {
            const p = spf[x];
            const rootP = find(p), rootFirst = find(first);
            parent[rootP] = rootFirst;
            while (x % p === 0) x /= p;
        }
    }
    // Each position can be filled only by a value from its own set.
    const order = [...nums].sort((a, b) => a - b);
    for (let i = 0; i < nums.length; i++) {
        const original = nums[i], target = order[i];
        const groupNow = find(spf[original]), groupGoal = find(spf[target]);
        if (original !== target && groupNow !== groupGoal) return false;
    }
    return true;
}

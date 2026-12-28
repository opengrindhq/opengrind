/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canSortWithGcdSwaps(nums) {
    const gcd = (a, b) => {
        while (b !== 0) [a, b] = [b, a % b];
        return a;
    };
    const n = nums.length;
    // Every position starts in a group of its own, named by its index.
    let group = Array.from({ length: n }, (_, i) => i);
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const shared = gcd(nums[i], nums[j]);
            if (shared > 1 && group[i] !== group[j]) {
                const old = group[j], now = group[i];
                group = group.map((g) => (g === old ? now : g));
            }
        }
    }
    // order[i] is where the value that belongs at position i stands now.
    const order = nums.map((_, i) => i).sort((a, b) => nums[a] - nums[b]);
    for (let pos = 0; pos < n; pos++) {
        if (group[pos] !== group[order[pos]]) return false;
    }
    return true;
}

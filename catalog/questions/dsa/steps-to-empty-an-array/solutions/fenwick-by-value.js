/**
 * @param {number[]} nums
 * @return {number}
 */
function countOperationsToEmptyArray(nums) {
    const n = nums.length;
    const tree = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        tree[i] += 1;
        const parent = i + (i & -i);
        if (parent <= n) tree[parent] += tree[i];
    }
    const remainingBefore = (i) => {
        let total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    };
    const order = nums.map((_, pos) => pos).sort((a, b) => nums[a] - nums[b]);
    let front = 0;
    let operations = 0;
    for (const pos of order) {
        const rotations = pos >= front
            ? remainingBefore(pos) - remainingBefore(front)
            : remainingBefore(n) - remainingBefore(front) + remainingBefore(pos);
        operations += rotations + 1;
        for (let i = pos + 1; i <= n; i += i & -i) tree[i] -= 1;
        front = pos + 1;
    }
    return operations;
}

// tree[i] (1-based) counts the numbers left in block i: the last `size` of the first i spots.
function buildTree(n) {
    const tree = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        tree[i] += 1;
        const size = i & -i;
        const parent = i + size;
        if (parent <= n) tree[parent] += tree[i];
    }
    return tree;
}

/**
 * @param {number[]} nums
 * @return {number}
 */
function countOperationsToEmptyArray(nums) {
    const n = nums.length;
    const tree = buildTree(n);
    const remainingBefore = (i) => {
        // Numbers still present among the first i spots.
        let total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    };
    const removeAt = (pos) => {
        for (let i = pos + 1; i <= n; i += i & -i) tree[i] -= 1;
    };
    const order = nums.map((_, pos) => pos).sort((a, b) => nums[a] - nums[b]);
    let front = 0; // the spot the front has reached, counted in the original array
    let operations = 0;
    for (const pos of order) {
        const beforeFront = remainingBefore(front);
        const beforePos = remainingBefore(pos);
        let rotations;
        if (pos >= front) {
            rotations = beforePos - beforeFront;
        } else {
            const remaining = remainingBefore(n);
            rotations = remaining - beforeFront + beforePos;
        }
        operations += rotations + 1;
        removeAt(pos);
        front = pos + 1;
    }
    return operations;
}

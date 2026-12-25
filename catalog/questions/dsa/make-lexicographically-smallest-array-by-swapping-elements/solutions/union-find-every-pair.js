/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number[]}
 */
function lexicographicallySmallestArray(nums, limit) {
    const n = nums.length;
    const parent = nums.map((_, i) => i);

    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    // Positions whose values are within the limit can trade, so they go in one group.
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const gap = Math.abs(nums[i] - nums[j]);
            if (gap <= limit) {
                parent[find(i)] = find(j);
            }
        }
    }

    const groups = new Map();
    for (let i = 0; i < n; i++) {
        const root = find(i);
        if (!groups.has(root)) groups.set(root, []);
        groups.get(root).push(i);
    }

    const answer = [...nums];
    for (const positions of groups.values()) {
        const values = positions.map((i) => nums[i]).sort((a, b) => a - b);
        positions.forEach((pos, t) => {
            const value = values[t];
            answer[pos] = value;
        });
    }
    return answer;
}

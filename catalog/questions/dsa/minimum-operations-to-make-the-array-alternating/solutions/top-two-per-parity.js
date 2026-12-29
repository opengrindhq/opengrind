/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumOperations(nums) {
    const n = nums.length;
    const sizes = [Math.ceil(n / 2), Math.floor(n / 2)];  // how many positions each parity has
    const top = [];
    for (let p = 0; p < 2; p++) {
        const counts = new Map();
        for (let i = p; i < n; i += 2) counts.set(nums[i], (counts.get(nums[i]) || 0) + 1);
        const best = [...counts].sort((a, b) => b[1] - a[1]).slice(0, 2);
        while (best.length < 2) best.push([-1, 0]);  // -1 is never a value in the array
        top.push(best);
    }
    let result = n;
    for (const [evenValue, evenCount] of top[0]) {
        for (const [oddValue, oddCount] of top[1]) {
            const evenChanges = sizes[0] - evenCount;
            const oddChanges = sizes[1] - oddCount;
            const changes = evenChanges + oddChanges;
            if (evenValue !== oddValue) result = Math.min(result, changes);
        }
    }
    return result;
}

/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @return {number[]}
 */
function minOperations(nums, queries) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    const prefix = [0]; // prefix[k] is the sum of the k smallest values
    for (let i = 0; i < n; i++) prefix.push(prefix[i] + values[i]);
    const total = prefix[n];
    const answers = [];
    for (const target of queries) {
        // Binary search: how many values are at most the target?
        let left = 0, right = n;
        while (left < right) {
            const mid = Math.floor((left + right) / 2);
            if (values[mid] <= target) left = mid + 1;
            else right = mid;
        }
        const smallCount = left;
        const largeCount = n - smallCount;
        const smallSum = prefix[smallCount];
        const largeSum = total - smallSum;
        const smallBlock = smallCount * target;
        const largeBlock = largeCount * target;
        const rise = smallBlock - smallSum; // steps up, for the values at most the target
        const fall = largeSum - largeBlock; // steps down, for the values above it
        answers.push(rise + fall);
    }
    return answers;
}

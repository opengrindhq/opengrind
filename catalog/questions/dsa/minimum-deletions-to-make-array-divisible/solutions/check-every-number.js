/**
 * @param {number[]} nums
 * @param {number[]} numsDivide
 * @return {number}
 */
function minOperations(nums, numsDivide) {
    // Smallest value first: to keep a value as the smallest one, everything before it must be deleted.
    const ordered = [...nums].sort((a, b) => a - b);
    let deleted = 0;
    for (const value of ordered) {
        let passed = 0;
        for (const target of numsDivide) {
            const left = target % value;
            if (left !== 0) break;
            passed++;
        }
        if (passed === numsDivide.length) return deleted;
        deleted++;
    }
    return -1;
}

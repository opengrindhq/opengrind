/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    let total = 0;
    let start = 0;
    for (let end = 1; end <= ordered.length; end++) {
        if (end === ordered.length || ordered[end] !== ordered[start]) {
            const count = end - start;
            if (count === 1) return -1;
            const moves = Math.floor((count + 2) / 3);
            total += moves;
            start = end;
        }
    }
    return total;
}

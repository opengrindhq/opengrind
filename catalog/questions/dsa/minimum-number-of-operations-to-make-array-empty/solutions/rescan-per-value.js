/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    let total = 0;
    for (const value of new Set(nums)) {
        let count = 0;
        for (const other of nums) {
            if (other === value) count++;
        }
        if (count === 1) return -1;
        const moves = Math.floor((count + 2) / 3);
        total += moves;
    }
    return total;
}

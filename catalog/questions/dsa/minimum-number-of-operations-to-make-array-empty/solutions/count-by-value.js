/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const counts = new Map();
    for (const value of nums) counts.set(value, (counts.get(value) || 0) + 1);
    let total = 0;
    for (const count of counts.values()) {
        if (count === 1) return -1;
        // A third of the copies, rounded up: triples, and pairs for what is left over.
        const moves = Math.floor((count + 2) / 3);
        total += moves;
    }
    return total;
}

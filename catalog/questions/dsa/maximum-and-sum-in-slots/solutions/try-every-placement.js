/**
 * @param {number[]} nums
 * @param {number} numSlots
 * @return {number}
 */
function maxAndSum(nums, numSlots) {
    const count = new Array(numSlots + 1).fill(0); // how many numbers each slot holds

    // The best final score when the numbers before i are placed and have scored total.
    function place(i, total) {
        if (i === nums.length) return total;
        const x = nums[i];
        let best = -1;
        for (let slot = 1; slot <= numSlots; slot++) {
            if (count[slot] < 2) {
                const gain = x & slot;
                count[slot] += 1;
                best = Math.max(best, place(i + 1, total + gain));
                count[slot] -= 1;
            }
        }
        return best;
    }

    return place(0, 0);
}

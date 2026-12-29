/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumOperations(nums) {
    const groups = [];
    for (let p = 0; p < 2; p++) {
        const counts = new Map();
        let size = 0;
        for (let i = p; i < nums.length; i += 2) {
            counts.set(nums[i], (counts.get(nums[i]) || 0) + 1);
            size++;
        }
        const options = [];  // [value, how many the group holds, changes to make the whole group that value]
        for (const [value, count] of counts) options.push([value, count, size - count]);
        if (options.length < 2) options.push([-1, 0, size]);  // a new value: -1 is never in the array
        groups.push(options);
    }
    let result = nums.length;
    for (const [evenValue, , evenChanges] of groups[0]) {
        for (const [oddValue, , oddChanges] of groups[1]) {
            const changes = evenChanges + oddChanges;
            if (evenValue !== oddValue) result = Math.min(result, changes);
        }
    }
    return result;
}

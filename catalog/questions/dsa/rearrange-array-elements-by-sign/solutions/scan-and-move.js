/**
 * @param {number[]} nums
 * @return {number[]}
 */
function rearrangeArray(nums) {
    const result = [...nums];
    for (let slot = 0; slot < result.length; slot++) {
        const wantPositive = slot % 2 === 0;
        // Find the first value at or after this slot with the wanted sign, and move it into the slot.
        let j = slot;
        while ((result[j] > 0) !== wantPositive) j++;
        const [value] = result.splice(j, 1);
        result.splice(slot, 0, value);
    }
    return result;
}

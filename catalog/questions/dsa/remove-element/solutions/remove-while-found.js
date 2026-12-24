/**
 * @param {number[]} nums
 * @param {number} val
 * @return {number[]}
 */
function removeElement(nums, val) {
    const result = [...nums];
    while (result.includes(val)) {
        const place = result.indexOf(val);
        result.splice(place, 1); // every number after it moves one place left
    }
    return result;
}

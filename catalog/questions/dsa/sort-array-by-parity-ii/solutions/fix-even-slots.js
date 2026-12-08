/**
 * @param {number[]} nums
 * @return {number[]}
 */
function sortByParitySlots(nums) {
    const result = [...nums];
    let oddSlot = 1;
    for (let evenSlot = 0; evenSlot < result.length; evenSlot += 2) {
        if (result[evenSlot] % 2 === 1) {
            while (result[oddSlot] % 2 === 1) oddSlot += 2;
            [result[evenSlot], result[oddSlot]] = [result[oddSlot], result[evenSlot]];
        }
    }
    return result;
}

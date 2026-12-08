/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canAliceWin(nums) {
    let singles = 0, doubles = 0;
    for (const x of nums) {
        if (x < 10) {
            singles += x;
        } else {
            doubles += x;
        }
    }
    return singles !== doubles;
}

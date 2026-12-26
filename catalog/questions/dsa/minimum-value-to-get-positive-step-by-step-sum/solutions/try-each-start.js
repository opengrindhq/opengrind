/**
 * @param {number[]} nums
 * @return {number}
 */
function minStartValue(nums) {
    let start = 1;
    while (true) {
        let total = start;
        let ok = true;
        for (const value of nums) {
            total += value;
            if (total < 1) {
                ok = false;
                break;
            }
        }
        if (ok) {
            return start;
        }
        start += 1;
    }
}

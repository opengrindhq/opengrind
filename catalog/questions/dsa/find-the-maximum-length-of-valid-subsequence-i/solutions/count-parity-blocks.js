/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumLength(nums) {
    let evens = 0, odds = 0, blocks = 0, previous = -1;
    for (const x of nums) {
        const parity = x % 2;
        if (parity === 0) {
            evens++;
        } else {
            odds++;
        }
        if (parity !== previous) {
            // A new block of equal parity starts here.
            blocks++;
            previous = parity;
        }
    }
    return Math.max(evens, odds, blocks);
}

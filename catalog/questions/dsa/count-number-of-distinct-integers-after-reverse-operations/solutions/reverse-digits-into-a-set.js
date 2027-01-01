/**
 * @param {number[]} nums
 * @return {number}
 */
function countDistinctIntegers(nums) {
    const seen = new Set();
    for (const x of nums) {
        seen.add(x);
        // Take digits off the end of x and build the reverse as a number, so leading zeros never appear.
        let rest = x;
        let reversedX = 0;
        while (rest > 0) {
            const digit = rest % 10;
            const shifted = reversedX * 10; // make room for one more digit
            reversedX = shifted + digit;
            rest = Math.floor(rest / 10);
        }
        seen.add(reversedX);
    }
    return seen.size;
}

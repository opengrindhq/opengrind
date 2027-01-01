/**
 * @param {number[]} nums
 * @return {number}
 */
function countDistinctIntegers(nums) {
    const full = [...nums];
    for (const x of nums) {
        let rest = x;
        let reversedX = 0;
        while (rest > 0) {
            const digit = rest % 10;
            const shifted = reversedX * 10; // make room for one more digit
            reversedX = shifted + digit;
            rest = Math.floor(rest / 10);
        }
        full.push(reversedX);
    }

    let count = 0;
    for (let i = 0; i < full.length; i++) {
        // Look for an equal value before position i. Only the first copy of a value is counted.
        let j = 0;
        while (j < i && full[j] !== full[i]) j++;
        if (j === i) count++;
    }
    return count;
}

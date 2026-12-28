/**
 * @param {number[]} nums
 * @return {number}
 */
function sumDigitDifferences(nums) {
    const digits = nums.map(String);
    let total = 0;
    for (let i = 0; i < digits.length; i++) {
        for (let j = i + 1; j < digits.length; j++) {
            const first = digits[i];
            const second = digits[j];
            let distance = 0;
            for (let k = 0; k < first.length; k++) {
                if (first[k] !== second[k]) distance++;
            }
            total += distance;
        }
    }
    return total;
}

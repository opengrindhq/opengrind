/**
 * @param {number[]} nums
 * @return {number}
 */
function countPairs(nums) {
    const n = nums.length;
    // options[k] is the number itself (no swap) plus every value one digit swap can make.
    const options = nums.map((x) => new Set([x]));
    for (let k = 0; k < n; k++) {
        const digits = String(nums[k]).split("");
        for (let a = 0; a < digits.length - 1; a++) {
            for (let b = a + 1; b < digits.length; b++) {
                const swapped = digits.slice();
                [swapped[a], swapped[b]] = [swapped[b], swapped[a]];
                const value = parseInt(swapped.join(""), 10);
                options[k].add(value);
            }
        }
    }

    let count = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const x = nums[i];
            const y = nums[j];
            const fromX = options[i];
            const fromY = options[j];
            // One swap on either side is enough; a swap on both sides is not allowed.
            if (fromX.has(y) || fromY.has(x)) count++;
        }
    }
    return count;
}

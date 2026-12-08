/**
 * @param {number[]} nums
 * @return {number}
 */
function countPairs(nums) {
    const n = nums.length;
    const options = nums.map((x) => {
        // The number itself (no swap) plus every value one digit swap can make.
        const digits = String(x).split("");
        const reachable = new Set([x]);
        for (let i = 0; i < digits.length; i++) {
            for (let j = i + 1; j < digits.length; j++) {
                const swapped = digits.slice();
                [swapped[i], swapped[j]] = [swapped[j], swapped[i]];
                reachable.add(parseInt(swapped.join(""), 10));
            }
        }
        return reachable;
    });
    let count = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            if (options[i].has(nums[j]) || options[j].has(nums[i])) count++;
        }
    }
    return count;
}

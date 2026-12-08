/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function threeSum(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    const answer = [];
    for (let i = 0; i + 2 < n; i++) {
        if (i > 0 && values[i] === values[i - 1]) {
            continue;
        }
        let left = i + 1, right = n - 1;
        while (left < right) {
            const total = values[i] + values[left] + values[right];
            if (total < 0) {
                left++;
            } else if (total > 0) {
                right--;
            } else {
                answer.push([values[i], values[left], values[right]]);
                left++;
                right--;
                while (left < right && values[left] === values[left - 1]) left++;
                while (left < right && values[right] === values[right + 1]) right--;
            }
        }
    }
    return answer;
}

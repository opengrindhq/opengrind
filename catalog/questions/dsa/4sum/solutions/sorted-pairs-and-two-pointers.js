/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[][]}
 */
function fourSum(nums, target) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    const answer = [];
    for (let i = 0; i < n - 3; i++) {
        const repeat = i > 0 && values[i] === values[i - 1];
        if (repeat) {  // every group that starts with this value is already found
            continue;
        }
        for (let j = i + 1; j < n - 2; j++) {
            const repeatPair = j > i + 1 && values[j] === values[j - 1];
            if (repeatPair) {  // every group with this fixed pair is already found
                continue;
            }
            let left = j + 1, right = n - 1;
            while (left < right) {
                const low = values[left], high = values[right];
                const total = values[i] + values[j] + low + high;
                if (total < target) {
                    left++;
                } else if (total > target) {
                    right--;
                } else {
                    answer.push([values[i], values[j], low, high]);
                    left++;
                    right--;
                    // Pass every copy of the two values just used.
                    while (left < right && values[left] === values[left - 1]) {
                        left++;
                    }
                    while (left < right && values[right] === values[right + 1]) {
                        right--;
                    }
                }
            }
        }
    }
    return answer;
}

function findPairsWithSum(nums, target) {
    const result = [];
    let left = 0, right = nums.length - 1;
    while (left < right) {
        const total = nums[left] + nums[right];
        if (total < target) {
            left++;
        } else if (total > target) {
            right--;
        } else if (nums[left] === nums[right]) {
            const count = right - left + 1;
            for (let p = 0; p < count * (count - 1) / 2; p++) result.push([nums[left], nums[right]]);
            break;
        } else {
            const a = nums[left], b = nums[right];
            let i = left;
            while (nums[i] === a) i++;
            let j = right;
            while (nums[j] === b) j--;
            const pairs = (i - left) * (right - j);
            for (let p = 0; p < pairs; p++) result.push([a, b]);
            left = i;
            right = j;
        }
    }
    return result;
}

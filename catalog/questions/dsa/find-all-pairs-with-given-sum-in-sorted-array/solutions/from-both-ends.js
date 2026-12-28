function findPairsWithSum(nums, target) {
    const result = [];
    let left = 0, right = nums.length - 1;
    while (left < right) {
        const low = nums[left], high = nums[right];
        const total = low + high;
        if (total < target) {
            left++;
        } else if (total > target) {
            right--;
        } else if (low === high) {
            // Sorted, so everything from left to right is one value: any two of them pair up.
            const count = right - left + 1;
            const others = count - 1;
            const pairs = count * others / 2;
            for (let p = 0; p < pairs; p++) result.push([low, high]);
            break;
        } else {
            let i = left;
            while (nums[i] === low) i++;
            let j = right;
            while (nums[j] === high) j--;
            // Every copy of low pairs with every copy of high.
            const lowCount = i - left;
            const highCount = right - j;
            const pairs = lowCount * highCount;
            for (let p = 0; p < pairs; p++) result.push([low, high]);
            left = i;
            right = j;
        }
    }
    return result;
}

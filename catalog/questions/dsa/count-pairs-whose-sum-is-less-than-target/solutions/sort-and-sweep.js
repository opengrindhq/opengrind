function countPairs(nums, target) {
    const values = [...nums].sort((a, b) => a - b);
    let count = 0;
    let left = 0;
    let right = values.length - 1;
    while (left < right) {
        if (values[left] + values[right] < target) {
            count += right - left;
            left++;
        } else {
            right--;
        }
    }
    return count;
}

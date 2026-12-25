function countPairs(nums, target) {
    const values = [...nums].sort((a, b) => a - b);
    let count = 0;
    let left = 0;
    let right = values.length - 1;
    while (left < right) {
        const partners = right - left; // every position after left, up to right
        const pairSum = values[left] + values[right];
        if (pairSum < target) {
            // Below the target with the largest partner left, so below it with every partner left.
            count += partners;
            left++;
        } else {
            right--;
        }
    }
    return count;
}

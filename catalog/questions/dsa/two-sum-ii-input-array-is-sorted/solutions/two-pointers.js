function twoSum(numbers, target) {
    let left = 0, right = numbers.length - 1;
    while (left < right) {
        const low = numbers[left];
        const high = numbers[right];
        const total = low + high;
        if (total === target) {
            return [left + 1, right + 1];
        }
        if (total < target) {
            left++;
        } else {
            right--;
        }
    }
    return [];
}

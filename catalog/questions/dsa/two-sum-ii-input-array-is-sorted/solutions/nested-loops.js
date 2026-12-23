function twoSum(numbers, target) {
    const n = numbers.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const total = numbers[i] + numbers[j];
            if (total === target) {
                return [i + 1, j + 1];
            }
        }
    }
    return [];
}

function findTriplets(nums) {
    const values = [...new Set(nums)].sort((x, y) => x - y);
    const result = [];
    for (let k = values.length - 1; k >= 2; k--) {
        const target = values[k] * values[k];
        let left = 0, right = k - 1;
        while (left < right) {
            const total = values[left] * values[left] + values[right] * values[right];
            if (total === target) {
                result.push([values[left], values[right], values[k]]);
                left++;
                right--;
            } else if (total < target) {
                left++;
            } else {
                right--;
            }
        }
    }
    return result;
}

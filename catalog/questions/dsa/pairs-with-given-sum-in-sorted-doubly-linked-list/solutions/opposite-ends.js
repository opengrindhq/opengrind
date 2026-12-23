function pairsWithSum(values, k) {
    let left = 0, right = values.length - 1;
    const result = [];
    while (left < right) {
        const low = values[left];
        const high = values[right];
        const total = low + high;
        if (total === k) {
            result.push([low, high]);
            left++;
            right--;
        } else if (total < k) {
            left++;
        } else {
            right--;
        }
    }
    return result;
}

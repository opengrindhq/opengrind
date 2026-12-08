function pairsWithSum(values, k) {
    let left = 0, right = values.length - 1;
    const result = [];
    while (left < right) {
        const total = values[left] + values[right];
        if (total === k) {
            result.push([values[left], values[right]]);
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

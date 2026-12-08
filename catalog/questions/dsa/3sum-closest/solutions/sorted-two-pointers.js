function threeSumClosest(nums, target) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    let best = values[0] + values[1] + values[2];
    for (let i = 0; i + 2 < n; i++) {
        let left = i + 1, right = n - 1;
        while (left < right) {
            const total = values[i] + values[left] + values[right];
            if (Math.abs(total - target) < Math.abs(best - target)) best = total;
            if (total < target) {
                left++;
            } else if (total > target) {
                right--;
            } else {
                return total;
            }
        }
    }
    return best;
}

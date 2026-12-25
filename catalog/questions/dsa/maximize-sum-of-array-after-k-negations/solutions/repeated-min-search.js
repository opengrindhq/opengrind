function largestSumAfterKNegations(nums, k) {
    const arr = nums.slice();
    let total = 0;
    for (const x of arr) total += x;
    for (let flip = 1; flip <= k; flip++) {
        let min_idx = 0;
        for (let i = 1; i < arr.length; i++) {
            if (arr[i] < arr[min_idx]) min_idx = i;
        }
        const min_val = arr[min_idx];
        arr[min_idx] = -min_val;
        total -= 2 * min_val; // a negative min_val raises the total
    }
    return total;
}

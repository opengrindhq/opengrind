function largestSumAfterKNegations(nums, k) {
    const arr = nums.slice().sort((a, b) => a - b);
    for (let i = 0; i < arr.length; i++) {
        if (arr[i] < 0 && k > 0) {
            arr[i] = -arr[i];
            k--;
        }
    }
    let sum = 0;
    let minVal = arr[0];
    for (let i = 0; i < arr.length; i++) {
        sum += arr[i];
        if (arr[i] < minVal) {
            minVal = arr[i];
        }
    }
    if (k % 2 === 1) {
        sum -= 2 * minVal;
    }
    return sum;
}

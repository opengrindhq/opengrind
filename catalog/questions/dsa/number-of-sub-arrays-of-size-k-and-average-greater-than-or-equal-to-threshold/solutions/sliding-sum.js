/**
 * @param {number[]} arr
 * @param {number} k
 * @param {number} threshold
 * @return {number}
 */
function numOfSubarrays(arr, k, threshold) {
    // A run's average is at least threshold exactly when its sum is at least k * threshold.
    const target = k * threshold;
    let window = 0;
    for (let i = 0; i < k; i++) {
        window += arr[i];
    }
    let count = window >= target ? 1 : 0;
    for (let i = k; i < arr.length; i++) {
        // The run moves one place right: arr[i - k] leaves on the left, arr[i] arrives on the right.
        window += arr[i] - arr[i - k];
        if (window >= target) {
            count++;
        }
    }
    return count;
}

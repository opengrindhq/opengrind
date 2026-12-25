/**
 * @param {number[]} arr
 * @param {number} k
 * @param {number} threshold
 * @return {number}
 */
function numOfSubarrays(arr, k, threshold) {
    // A run's average is at least threshold exactly when its sum is at least k * threshold.
    const target = k * threshold;
    let first = 0;  // the first run, added up once
    for (let i = 0; i < k; i++) {
        first += arr[i];
    }
    let window = first;
    let count = window >= target ? 1 : 0;
    for (let i = k; i < arr.length; i++) {
        const entering = arr[i];
        const leaving = arr[i - k];
        window += entering - leaving;
        if (window >= target) {
            count++;
        }
    }
    return count;
}

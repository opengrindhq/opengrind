/**
 * @param {number[]} arr
 * @param {number} k
 * @param {number} threshold
 * @return {number}
 */
function numOfSubarrays(arr, k, threshold) {
    // A run's average is at least threshold exactly when its sum is at least k * threshold.
    const target = k * threshold;
    let count = 0;
    for (let start = 0; start + k <= arr.length; start++) {
        let total = 0;  // every number of this run, from scratch
        for (let j = start; j < start + k; j++) total += arr[j];
        if (total >= target) count++;
    }
    return count;
}

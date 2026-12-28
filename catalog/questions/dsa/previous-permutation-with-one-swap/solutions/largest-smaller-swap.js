/**
 * @param {number[]} arr
 * @return {number[]}
 */
function prevPermOpt1(arr) {
    const last = arr.length - 1;
    let tail = last;  // from tail to the end, the values never fall
    let i = tail - 1;
    while (i >= 0 && arr[i] <= arr[tail]) {
        tail = i;
        i--;
    }
    if (i < 0) return arr.slice();  // no value has a smaller one after it
    // The tail is in order, so the first value below arr[i] from the right is the largest one below it.
    let j = last;
    while (arr[j] >= arr[i]) j--;
    const lower = arr[j];
    // Take the leftmost copy: it puts the bigger value further forward.
    while (j > tail && arr[j - 1] === lower) j--;
    const result = arr.slice();
    result[i] = arr[j];
    result[j] = arr[i];
    return result;
}

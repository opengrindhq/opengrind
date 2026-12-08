/**
 * @param {number[]} arr
 * @return {number[]}
 */
function prevPermOpt1(arr) {
    const n = arr.length;
    // The last drop: everything after this place is in order.
    let i = n - 2;
    while (i >= 0 && arr[i] <= arr[i + 1]) i--;
    if (i < 0) return arr.slice();
    // The rightmost value below arr[i], then the leftmost copy of it.
    let j = n - 1;
    while (arr[j] >= arr[i]) j--;
    while (j - 1 > i && arr[j - 1] === arr[j]) j--;
    const result = arr.slice();
    [result[i], result[j]] = [result[j], result[i]];
    return result;
}

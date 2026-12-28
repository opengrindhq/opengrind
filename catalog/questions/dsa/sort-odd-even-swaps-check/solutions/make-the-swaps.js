/**
 * @param {number[]} arr
 * @return {number}
 */
function canSortByParitySwaps(arr) {
    arr = [...arr];
    for (let i = 1; i < arr.length; i++) {
        // Walk the value at i left, past every bigger value.
        for (let j = i; j > 0; j--) {
            const left = arr[j - 1], right = arr[j];
            if (left <= right) break;
            if (left % 2 === right % 2) return 0; // out of order, and this pair may never swap
            arr[j - 1] = right;
            arr[j] = left;
        }
    }
    return 1;
}

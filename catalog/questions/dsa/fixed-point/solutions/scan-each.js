/**
 * @param {number[]} arr
 * @return {number}
 */
function fixedPoint(arr) {
    for (let i = 0; i < arr.length; i++) {
        const value = arr[i];
        if (value === i) {
            return i;
        }
    }
    return -1;
}

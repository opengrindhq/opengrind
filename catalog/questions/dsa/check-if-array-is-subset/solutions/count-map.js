/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {boolean}
 */
function isSubset(arr1, arr2) {
    const counts = new Map();
    for (const value of arr1) {
        counts.set(value, (counts.get(value) || 0) + 1);
    }
    for (const value of arr2) {
        const left = counts.get(value) || 0;
        if (left === 0) {
            return false;
        }
        counts.set(value, left - 1);
    }
    return true;
}

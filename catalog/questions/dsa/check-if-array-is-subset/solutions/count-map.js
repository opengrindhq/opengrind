/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {boolean}
 */
function isSubset(arr1, arr2) {
    const counts = new Map();
    for (const x of arr1) {
        counts.set(x, (counts.get(x) || 0) + 1);
    }
    for (const x of arr2) {
        const left = counts.get(x) || 0;
        if (left === 0) {
            return false;
        }
        counts.set(x, left - 1);
    }
    return true;
}

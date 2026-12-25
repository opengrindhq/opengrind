/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {boolean}
 */
function isSubset(arr1, arr2) {
    const pool = arr1.slice();  // the copies nobody has used yet
    for (const value of arr2) {
        const place = pool.indexOf(value);
        if (place === -1) {
            return false;  // no copy of this value is left
        }
        pool.splice(place, 1);  // used: it can't match another value
    }
    return true;
}

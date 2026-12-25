/**
 * @param {number[]} arr
 * @return {boolean}
 */
function checkIfExist(arr) {
    const seen = new Set();
    for (let i = 0; i < arr.length; i++) {
        const x = arr[i];
        const twice = 2 * x;
        const even = x % 2 === 0;
        const half = x / 2; // only a whole number when x is even
        if (seen.has(twice) || (even && seen.has(half))) return true;
        seen.add(x); // added after asking, so x can't find itself
    }
    return false;
}

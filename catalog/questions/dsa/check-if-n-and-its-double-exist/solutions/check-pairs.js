/**
 * @param {number[]} arr
 * @return {boolean}
 */
function checkIfExist(arr) {
    const n = arr.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const twice = 2 * arr[j];
            if (i !== j && arr[i] === twice) return true;
        }
    }
    return false;
}

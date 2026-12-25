/**
 * @param {number[]} arr
 * @return {number}
 */
function countPairs(arr) {
    let total = 0;
    const n = arr.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const matches = arr[i] === -arr[j];
            if (matches) total++;
        }
    }
    return total;
}

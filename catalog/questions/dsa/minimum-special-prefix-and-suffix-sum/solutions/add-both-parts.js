/**
 * @param {number[]} arr
 * @return {number}
 */
function minSpecialSum(arr) {
    const n = arr.length;
    let best = Infinity;
    for (let i = 0; i < n; i++) {
        let first = 0;
        for (let j = 0; j <= i; j++) first += arr[j];
        let second = 0;
        // Starts at i, not i + 1: arr[i] is in both parts.
        for (let j = i; j < n; j++) second += arr[j];
        const special = first + second;
        best = Math.min(best, special);
    }
    return best;
}

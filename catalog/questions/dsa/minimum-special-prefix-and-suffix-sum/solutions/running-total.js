/**
 * @param {number[]} arr
 * @return {number}
 */
function minSpecialSum(arr) {
    let total = 0;
    for (const x of arr) total += x;
    let first = 0;
    let best = Infinity;
    for (let i = 0; i < arr.length; i++) {
        const x = arr[i];
        // first still holds the sum before i, so the rest of the total is the part from i onward.
        const second = total - first;
        first += x;
        const special = first + second;
        best = Math.min(best, special);
    }
    return best;
}

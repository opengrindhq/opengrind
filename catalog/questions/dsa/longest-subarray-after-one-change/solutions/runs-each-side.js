/**
 * @param {number[]} arr
 * @return {number}
 */
function longestAfterOneChange(arr) {
    const n = arr.length;
    const upTo = new Array(n).fill(1);
    const fromHere = new Array(n).fill(1);
    for (let i = 1; i < n; i++) {
        if (arr[i] > arr[i - 1]) upTo[i] = upTo[i - 1] + 1;
    }
    for (let i = n - 2; i >= 0; i--) {
        if (arr[i] < arr[i + 1]) fromHere[i] = fromHere[i + 1] + 1;
    }
    let best = 1;
    for (const v of upTo) best = Math.max(best, v);
    for (let i = 0; i < n; i++) {
        if (i >= 1) best = Math.max(best, upTo[i - 1] + 1);
        if (i + 1 < n) best = Math.max(best, fromHere[i + 1] + 1);
        // A whole number must fit strictly between the two neighbours.
        if (i > 0 && i < n - 1 && arr[i + 1] - arr[i - 1] >= 2) {
            best = Math.max(best, upTo[i - 1] + 1 + fromHere[i + 1]);
        }
    }
    return best;
}

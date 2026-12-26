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
        // The runs next to position i, once its value is changed.
        const left = i >= 1 ? upTo[i - 1] : 0;
        const right = i + 1 < n ? fromHere[i + 1] : 0;
        if (i >= 1) best = Math.max(best, left + 1);
        if (i + 1 < n) best = Math.max(best, right + 1);
        if (i > 0 && i < n - 1) {
            // An integer must fit strictly between the two neighbours.
            const gap = arr[i + 1] - arr[i - 1];
            if (gap >= 2) best = Math.max(best, left + 1 + right);
        }
    }
    return best;
}

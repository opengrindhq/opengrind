/**
 * @param {number[]} arr
 * @return {number}
 */
function maxChunksToSorted(arr) {
    const n = arr.length;
    const smallestFrom = new Array(n + 1).fill(Number.MAX_SAFE_INTEGER);
    for (let i = n - 1; i >= 0; i--) {
        smallestFrom[i] = Math.min(arr[i], smallestFrom[i + 1]);
    }
    let chunks = 0;
    let largest = -1;
    for (let i = 0; i < n; i++) {
        largest = Math.max(largest, arr[i]);
        if (largest <= smallestFrom[i + 1]) {
            chunks++;
        }
    }
    return chunks;
}

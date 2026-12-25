/**
 * @param {number[]} arr
 * @return {number}
 */
function maxChunksToSorted(arr) {
    const n = arr.length;
    const noValueAfter = Number.MAX_SAFE_INTEGER;
    const smallestFrom = new Array(n + 1).fill(noValueAfter);
    for (let j = n - 1; j >= 0; j--) {
        const smallestFurther = smallestFrom[j + 1];
        smallestFrom[j] = Math.min(arr[j], smallestFurther);
    }
    let chunks = 0;
    let largest = -1;
    for (let i = 0; i < n; i++) {
        largest = Math.max(largest, arr[i]);
        const smallestAfter = smallestFrom[i + 1];
        if (largest <= smallestAfter) {
            chunks++;
        }
    }
    return chunks;
}

/**
 * @param {number[]} arr
 * @return {number}
 */
function maxChunksToSorted(arr) {
    const n = arr.length;
    const noValueAfter = Number.MAX_SAFE_INTEGER;
    let chunks = 0;
    for (let i = 0; i < n; i++) {
        let leftLargest = arr[0];
        for (let j = 1; j <= i; j++) {
            leftLargest = Math.max(leftLargest, arr[j]);
        }
        let rightSmallest = noValueAfter;
        for (let j = i + 1; j < n; j++) {
            rightSmallest = Math.min(rightSmallest, arr[j]);
        }
        if (leftLargest <= rightSmallest) {
            chunks++;
        }
    }
    return chunks;
}

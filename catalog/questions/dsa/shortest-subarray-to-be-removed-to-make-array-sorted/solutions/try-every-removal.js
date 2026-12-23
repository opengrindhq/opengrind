/**
 * @param {number[]} arr
 * @return {number}
 */
function findLengthOfShortestSubarray(arr) {
    const n = arr.length;
    let best = n;  // removing everything always works
    for (let left = 0; left <= n; left++) {
        let shortest = n;  // the shortest block starting at left that works
        for (let right = left; right <= n; right++) {
            // Cut out arr[left..right-1] and check what is left.
            const rest = arr.slice(0, left).concat(arr.slice(right));
            if (rest.every((value, i) => i === 0 || rest[i - 1] <= value)) {
                shortest = Math.min(shortest, right - left);
            }
        }
        best = Math.min(best, shortest);
    }
    return best;
}

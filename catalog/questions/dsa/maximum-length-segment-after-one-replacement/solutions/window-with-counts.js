/**
 * @param {number[]} arr
 * @return {number}
 */
function maxConsistentSegment(arr) {
    const counts = new Map();
    let left = 0, most = 0, best = 0;
    for (let right = 0; right < arr.length; right++) {
        const c = (counts.get(arr[right]) || 0) + 1;
        counts.set(arr[right], c);
        most = Math.max(most, c);
        if (right - left + 1 - most > 1) {
            counts.set(arr[left], counts.get(arr[left]) - 1);
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}

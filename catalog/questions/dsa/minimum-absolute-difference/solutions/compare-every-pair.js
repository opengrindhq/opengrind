/**
 * @param {number[]} arr
 * @return {number[][]}
 */
function minimumAbsDifference(arr) {
    const n = arr.length;
    let best = Math.abs(arr[0] - arr[1]);
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const low = Math.min(arr[i], arr[j]);
            const high = Math.max(arr[i], arr[j]);
            const gap = high - low;
            best = Math.min(best, gap);
        }
    }
    const pairs = [];
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const low = Math.min(arr[i], arr[j]);
            const high = Math.max(arr[i], arr[j]);
            const gap = high - low;
            if (gap === best) pairs.push([low, high]);
        }
    }
    // Two pairs that tie never share their smaller value, so comparing it is enough.
    return pairs.sort((p, q) => p[0] - q[0]);
}

/**
 * @param {number[]} nums
 * @param {number[]} target
 * @return {number}
 */
function minimumOperations(nums, target) {
    const n = nums.length;
    const now = nums.slice();
    let moves = 0;
    for (let start = 0; start < n; start++) {
        while (now[start] !== target[start]) {
            const step = now[start] < target[start] ? 1 : -1;
            // Stretch the run over every neighbor that still has to go the same way.
            let end = start;
            while (end + 1 < n && (target[end + 1] - now[end + 1]) * step > 0) end++;
            for (let i = start; i <= end; i++) now[i] += step;
            moves++;
        }
    }
    return moves;
}

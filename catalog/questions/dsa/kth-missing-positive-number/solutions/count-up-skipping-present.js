/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function findKthPositive(arr, k) {
    const present = new Set(arr);
    let candidate = 0, missing = 0;
    while (true) {
        candidate++;
        if (!present.has(candidate)) {
            missing++;
            if (missing === k) {
                return candidate;
            }
        }
    }
}

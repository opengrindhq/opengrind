/**
 * @param {number[]} nums
 * @param {number} m
 * @return {boolean}
 */
function canSplitArray(nums, m) {
    const n = nums.length;
    // works[left][right]: the piece nums[left..right] may exist and can be cut down to single values.
    const works = Array.from({ length: n }, () => new Array(n).fill(false));
    for (let i = 0; i < n; i++) {
        works[i][i] = true;
    }

    for (let length = 2; length <= n; length++) {
        for (let left = 0; left + length <= n; left++) {
            const right = left + length - 1;
            let pieceSum = 0;
            for (let i = left; i <= right; i++) {
                pieceSum += nums[i];
            }
            // Only the whole list, which no cut made, may fall short of m.
            if (pieceSum < m && length < n) {
                continue;
            }
            for (let cut = left; cut < right; cut++) {
                if (works[left][cut] && works[cut + 1][right]) {
                    works[left][right] = true;
                    break;
                }
            }
        }
    }
    return works[0][n - 1];
}

/**
 * @param {number[][]} nums
 * @return {number[]}
 */
function findDiagonalOrder(nums) {
    const cells = [];
    for (let i = 0; i < nums.length; i++) {
        for (let j = 0; j < nums[i].length; j++) {
            const value = nums[i][j];
            cells.push([i + j, -i, value]);
        }
    }
    cells.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const out = [];
    for (const [d, rowKey, value] of cells) {
        out.push(value);
    }
    return out;
}

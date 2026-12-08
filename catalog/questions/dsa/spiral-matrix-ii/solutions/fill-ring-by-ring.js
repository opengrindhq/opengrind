/**
 * @param {number} n
 * @return {number[][]}
 */
function generateMatrix(n) {
    const grid = Array.from({ length: n }, () => new Array(n).fill(0));
    let top = 0, bottom = n - 1, left = 0, right = n - 1;
    let value = 1;
    while (top <= bottom && left <= right) {
        for (let col = left; col <= right; col++) grid[top][col] = value++;
        top++;
        for (let row = top; row <= bottom; row++) grid[row][right] = value++;
        right--;
        if (top <= bottom) {
            for (let col = right; col >= left; col--) grid[bottom][col] = value++;
            bottom--;
        }
        if (left <= right) {
            for (let row = bottom; row >= top; row--) grid[row][left] = value++;
            left++;
        }
    }
    return grid;
}

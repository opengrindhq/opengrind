/**
 * @param {number[][]} grid
 * @return {number}
 */
function minSwaps(grid) {
    const n = grid.length;
    // zeros[r]: how many zeros row r ends with.
    const zeros = [];
    for (let r = 0; r < n; r++) {
        let count = 0;
        while (count < n && grid[r][n - 1 - count] === 0) count++;
        zeros.push(count);
    }
    let swaps = 0;
    for (let i = 0; i < n; i++) {
        const need = n - 1 - i;
        let j = i;
        while (j < n && zeros[j] < need) j++;
        if (j === n) return -1;
        // Move the row up one neighbour at a time; each move is one swap, and the rows it passes shift down.
        const moves = j - i;
        swaps += moves;
        const [row] = zeros.splice(j, 1);
        zeros.splice(i, 0, row);
    }
    return swaps;
}

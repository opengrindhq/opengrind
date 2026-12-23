function minimumTotal(triangle) {
    // The smallest total from this number down to the bottom row.
    function walk(row, col) {
        if (row === triangle.length) return 0;  // past the bottom row: nothing left to add
        const number = triangle[row][col];
        const below = walk(row + 1, col);
        const right = walk(row + 1, col + 1);
        const smaller = Math.min(below, right);
        const total = number + smaller;
        return total;
    }

    const answer = walk(0, 0);
    return answer;
}

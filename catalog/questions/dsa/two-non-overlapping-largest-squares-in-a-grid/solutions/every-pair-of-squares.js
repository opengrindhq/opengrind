function usable(grid, r, c, side) {
    for (let i = r; i < r + side; i++) {
        for (let j = c; j < c + side; j++) {
            if (!grid[i][j]) return false;
        }
    }
    return true;
}

function largestSquarePair(grid) {
    const rows = grid.length, cols = grid[0].length;
    for (let side = Math.min(rows, cols); side > 0; side--) {
        // Every usable square of this side, as the row and column of its top-left cell.
        const squares = [];
        for (let r = 0; r + side <= rows; r++) {
            for (let c = 0; c + side <= cols; c++) {
                if (usable(grid, r, c, side)) squares.push([r, c]);
            }
        }
        for (let second = 0; second < squares.length; second++) {
            for (let first = 0; first < second; first++) {
                const [r1, c1] = squares[first];
                const [r2, c2] = squares[second];
                const rowGap = r2 - r1;
                const colGap = Math.abs(c2 - c1);
                const apart = rowGap >= side || colGap >= side;
                if (apart) return side;
            }
        }
    }
    return 0;
}

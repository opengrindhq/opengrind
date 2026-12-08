function canMakeSquare(grid) {
    for (let top = 0; top < 2; top++) {
        for (let left = 0; left < 2; left++) {
            let blacks = 0;
            for (let r = top; r <= top + 1; r++) {
                for (let c = left; c <= left + 1; c++) {
                    if (grid[r][c] === 'B') blacks++;
                }
            }
            if (blacks !== 2) return true;
        }
    }
    return false;
}

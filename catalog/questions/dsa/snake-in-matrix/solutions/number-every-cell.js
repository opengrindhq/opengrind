/**
 * @param {number} n
 * @param {string[]} commands
 * @return {number}
 */
function finalPositionOfSnake(n, commands) {
    const cells = [];
    let number = 0;
    for (let r = 0; r < n; r++) {
        const line = [];
        for (let c = 0; c < n; c++) line.push(number++);
        cells.push(line);
    }
    let row = 0, col = 0;
    for (const command of commands) {
        if (command === "UP") row--;
        else if (command === "DOWN") row++;
        else if (command === "LEFT") col--;
        else col++;
    }
    return cells[row][col];
}

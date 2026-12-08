/**
 * @param {number} n
 * @param {string[]} commands
 * @return {number}
 */
function finalPositionOfSnake(n, commands) {
    let row = 0, col = 0;
    for (const command of commands) {
        if (command === "UP") row--;
        else if (command === "DOWN") row++;
        else if (command === "LEFT") col--;
        else col++;
    }
    return row * n + col;
}

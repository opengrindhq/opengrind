function countBattleships(board) {
    const rows = board.length, cols = board[0].length;
    const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
    const dy = [1, -1, 0, 0], dx = [0, 0, 1, -1];
    let count = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (board[r][c] !== 'X' || seen[r][c]) continue;
            count++;
            seen[r][c] = true;
            const stack = [[r, c]];
            while (stack.length > 0) {
                const [y, x] = stack.pop();
                for (let k = 0; k < 4; k++) {
                    const ny = y + dy[k], nx = x + dx[k];
                    if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && board[ny][nx] === 'X' && !seen[ny][nx]) {
                        seen[ny][nx] = true;
                        stack.push([ny, nx]);
                    }
                }
            }
        }
    }
    return count;
}

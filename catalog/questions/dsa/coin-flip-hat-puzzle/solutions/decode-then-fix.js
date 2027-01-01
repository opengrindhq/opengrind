function coinToFlip(board, secret) {
    let value = 0;
    for (let r = 0; r < 8; r++)
        for (let c = 0; c < 8; c++)
            if (board[r][c]) {
                const number = r * 8 + c;
                value ^= number;
            }
    const gap = value ^ secret;
    return gap !== 0 ? gap : -1;
}

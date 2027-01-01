function coinToFlip(board, secret) {
    for (let flip = -1; flip < 64; flip++) { // -1 flips nothing
        // The cells that show heads after this flip: the flipped coin shows its other side.
        const heads = [];
        for (let n = 0; n < 64; n++)
            if ((board[Math.floor(n / 8)][n % 8] === 1) !== (n === flip)) heads.push(n);
        let value = 0;
        for (const number of heads) value ^= number;
        if (value === secret) return flip;
    }
    return -1;
}

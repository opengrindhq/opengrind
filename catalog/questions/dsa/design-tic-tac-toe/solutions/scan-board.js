class TicTacToe {
    constructor(n) {
        this.n = n;
        this.board = Array.from({ length: n }, () => new Array(n).fill(0));
    }

    move(row, col, player) {
        const n = this.n, b = this.board;
        b[row][col] = player;
        const lines = b.map((line) => [...line]);
        for (let c = 0; c < n; c++) lines.push(b.map((line) => line[c]));
        lines.push(b.map((line, i) => line[i]));
        lines.push(b.map((line, i) => line[n - 1 - i]));
        for (const line of lines) {
            if (line[0] !== 0 && line.every((x) => x === line[0])) return line[0];
        }
        return 0;
    }
}

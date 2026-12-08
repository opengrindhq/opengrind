class TicTacToe {
    constructor(n) {
        this.n = n;
        this.rows = [null, new Array(n).fill(0), new Array(n).fill(0)];
        this.cols = [null, new Array(n).fill(0), new Array(n).fill(0)];
        this.diag = [0, 0, 0];
        this.anti = [0, 0, 0];
    }

    move(row, col, player) {
        const n = this.n;
        this.rows[player][row]++;
        this.cols[player][col]++;
        if (row === col) this.diag[player]++;
        if (row + col === n - 1) this.anti[player]++;
        if (this.rows[player][row] === n || this.cols[player][col] === n ||
            this.diag[player] === n || this.anti[player] === n) {
            return player;
        }
        return 0;
    }
}

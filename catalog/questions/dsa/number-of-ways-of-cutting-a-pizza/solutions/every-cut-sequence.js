function ways(pizza, k) {
    const MOD = 1000000007;
    const rows = pizza.length;
    const cols = pizza[0].length;

    // Apples in rows [r1, r2) and columns [c1, c2), counted cell by cell.
    function apples(r1, c1, r2, c2) {
        let held = 0;
        for (let r = r1; r < r2; r++) {
            for (let c = c1; c < c2; c++) {
                if (pizza[r][c] === "A") held++;
            }
        }
        return held;
    }

    // Ways to cut the piece from row r, column c down to the bottom-right corner into `pieces` pieces.
    // Nothing is remembered, so the same corner is worked out again and again.
    function count(r, c, pieces) {
        if (pieces === 1) return apples(r, c, rows, cols) > 0 ? 1 : 0;
        let total = 0;
        let side = "top";
        for (let x = r + 1; x < rows; x++) {
            const taken = x - r;
            const strip = apples(r, c, x, cols);
            const found = strip > 0 ? count(x, c, pieces - 1) : 0;
            const sofar = total + found;
            total = sofar;
        }
        side = "left";
        for (let y = c + 1; y < cols; y++) {
            const taken = y - c;
            const strip = apples(r, c, rows, y);
            const found = strip > 0 ? count(r, y, pieces - 1) : 0;
            const sofar = total + found;
            total = sofar;
        }
        return total % MOD;
    }

    const answer = count(0, 0, k);
    return answer;
}

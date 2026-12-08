/**
 * @param {string[][]} board
 * @return {void} Do not return anything, modify board in-place instead.
 */
function solveSudoku(board) {
    const ALL = 0b1111111110;  // bits 1 to 9: the digits still allowed
    const rows = new Array(9).fill(0), cols = new Array(9).fill(0), boxes = new Array(9).fill(0);
    const boxOf = (r, c) => 3 * Math.floor(r / 3) + Math.floor(c / 3);
    const bitCount = (x) => {
        let n = 0;
        while (x) {
            x &= x - 1;
            n++;
        }
        return n;
    };
    const todo = [];
    for (let r = 0; r < 9; r++) {
        for (let c = 0; c < 9; c++) {
            if (board[r][c] === '.') {
                todo.push([r, c]);
            } else {
                const bit = 1 << Number(board[r][c]);
                rows[r] |= bit;
                cols[c] |= bit;
                boxes[boxOf(r, c)] |= bit;
            }
        }
    }
    const options = (r, c) => ALL & ~(rows[r] | cols[c] | boxes[boxOf(r, c)]);
    const fill = (left) => {
        if (left.length === 0) return true;
        // The blank with the fewest digits left is the most constrained one: try it first.
        let best = 0, fewest = 10;
        for (let i = 0; i < left.length; i++) {
            const n = bitCount(options(left[i][0], left[i][1]));
            if (n < fewest) {
                fewest = n;
                best = i;
            }
        }
        [left[best], left[left.length - 1]] = [left[left.length - 1], left[best]];
        const [r, c] = left.pop();
        const mask = options(r, c);
        const b = boxOf(r, c);
        for (let d = 1; d <= 9; d++) {
            const bit = 1 << d;
            if (mask & bit) {
                board[r][c] = String(d);
                rows[r] |= bit;
                cols[c] |= bit;
                boxes[b] |= bit;
                if (fill(left)) return true;
                rows[r] ^= bit;
                cols[c] ^= bit;
                boxes[b] ^= bit;
            }
        }
        board[r][c] = '.';
        left.push([r, c]);
        return false;
    };
    fill(todo);
}

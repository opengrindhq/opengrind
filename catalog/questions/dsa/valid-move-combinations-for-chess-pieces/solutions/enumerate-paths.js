/**
 * @param {string[]} pieces
 * @param {number[][]} positions
 * @return {number}
 */
function countCombinations(pieces, positions) {
    const LINES = {
        rook: [[1, 0], [-1, 0], [0, 1], [0, -1]],
        bishop: [[1, 1], [1, -1], [-1, 1], [-1, -1]],
        queen: [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]],
    };
    // One destination for one piece: where it stands at each second 0 to 7, and how many steps it takes.
    const choicesFor = (piece, r, c) => {
        const out = [{ row: new Array(8).fill(r), col: new Array(8).fill(c), steps: 0 }];
        for (const [dr, dc] of LINES[piece]) {
            for (let steps = 1; steps <= 7; steps++) {
                const nr = r + dr * steps, nc = c + dc * steps;
                if (nr < 1 || nr > 8 || nc < 1 || nc > 8) break;
                const row = [], col = [];
                for (let t = 0; t < 8; t++) {
                    const k = Math.min(t, steps);
                    row.push(r + dr * k);
                    col.push(c + dc * k);
                }
                out.push({ row, col, steps });
            }
        }
        return out;
    };
    const options = pieces.map((piece, i) => choicesFor(piece, positions[i][0], positions[i][1]));

    const valid = (chosen) => {
        const horizon = Math.max(...chosen.map((ch) => ch.steps));
        // Every second up to the last arrival, the pieces must stand on different squares.
        for (let t = 1; t <= horizon; t++) {
            for (let i = 0; i < chosen.length; i++) {
                for (let j = i + 1; j < chosen.length; j++) {
                    if (chosen[i].row[t] === chosen[j].row[t] && chosen[i].col[t] === chosen[j].col[t]) {
                        return false;
                    }
                }
            }
        }
        return true;
    };

    let count = 0;
    const chosen = new Array(pieces.length);
    const walk = (i) => {
        if (i === pieces.length) {
            if (valid(chosen)) count++;
            return;
        }
        for (const ch of options[i]) {
            chosen[i] = ch;
            walk(i + 1);
        }
    };
    walk(0);
    return count;
}

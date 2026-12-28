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
    const onBoard = (r, c) => 1 <= r && r <= 8 && 1 <= c && c <= 8;

    // Stay put, or travel along one of the piece's lines to a square on the board.
    // path is the square the piece stands on at seconds 0 to 7, steps how many seconds it travels before it stops.
    const choicesFor = (piece, r, c) => {
        const choices = [{ path: new Array(8).fill([r, c]), steps: 0 }];
        for (const [dr, dc] of LINES[piece]) {
            // How many squares this line has before the edge of the board.
            let reach = 0;
            while (onBoard(r + dr * (reach + 1), c + dc * (reach + 1))) reach++;
            for (let steps = 1; steps <= reach; steps++) {
                const path = [];
                for (let t = 0; t < 8; t++) {
                    const walked = Math.min(t, steps);
                    path.push([r + dr * walked, c + dc * walked]);
                }
                choices.push({ path, steps });
            }
        }
        return choices;
    };
    const options = pieces.map((piece, i) => choicesFor(piece, positions[i][0], positions[i][1]));

    // The first second at which two pieces share a square, or 0 if they never do.
    const firstClash = (chosen) => {
        // Nothing moves after the last arrival, so the check stops there.
        const lastArrival = Math.max(...chosen.map((choice) => choice.steps));
        for (let t = 1; t <= lastArrival; t++) {
            for (let i = 0; i < chosen.length; i++) {
                for (let j = i + 1; j < chosen.length; j++) {
                    const a = chosen[i].path[t], b = chosen[j].path[t];
                    if (a[0] === b[0] && a[1] === b[1]) return t;
                }
            }
        }
        return 0;
    };

    // Pieces before i have their choice. Counts the ways to finish that never clash.
    const chosen = new Array(pieces.length);
    const countFrom = (i) => {
        if (i === pieces.length) {
            return firstClash(chosen) === 0 ? 1 : 0;
        }
        let count = 0;
        for (const choice of options[i]) {
            chosen[i] = choice;
            count += countFrom(i + 1);
        }
        return count;
    };
    return countFrom(0);
}

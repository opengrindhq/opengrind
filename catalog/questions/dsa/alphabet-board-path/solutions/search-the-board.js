const BOARD = ["abcde", "fghij", "klmno", "pqrst", "uvwxy", "z"];
const MOVES = [["U", -1, 0], ["D", 1, 0], ["L", 0, -1], ["R", 0, 1]];

/**
 * @param {string} target
 * @return {string}
 */
function alphabetBoardPath(target) {
    const out = [];
    let r = 0, c = 0;
    for (const ch of target) {
        // found: each letter reached so far, with the keys that reach it from the last letter typed.
        const found = new Map([[BOARD[r][c], ""]]);
        const queue = [[r, c]];
        for (let head = 0; head < queue.length; head++) {
            [r, c] = queue[head];
            const letter = BOARD[r][c];
            if (letter === ch) break;
            for (const [key, dr, dc] of MOVES) {
                const nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < BOARD.length && nc >= 0 && nc < BOARD[nr].length) {
                    const beside = BOARD[nr][nc];
                    if (!found.has(beside)) {
                        found.set(beside, found.get(letter) + key);
                        queue.push([nr, nc]);
                    }
                }
            }
        }
        out.push(found.get(ch) + "!");
    }
    return out.join("");
}

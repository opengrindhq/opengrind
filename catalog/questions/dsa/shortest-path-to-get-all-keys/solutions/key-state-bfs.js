/**
 * @param {string[]} grid
 * @return {number}
 */
function shortestPathAllKeys(grid) {
    const rows = grid.length, cols = grid[0].length;
    let startR = 0, startC = 0, keyCount = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            const ch = grid[r][c];
            if (ch === "@") {
                startR = r;
                startC = c;
            } else if (ch >= "a" && ch <= "z") {
                keyCount++;
            }
        }
    }
    const everything = (1 << keyCount) - 1;
    // A state is a cell and the keys held there; with at most six keys, the bit set fits in 64 values.
    const stateOf = (r, c, held) => (r * cols + c) * 64 + held;
    const seen = new Set([stateOf(startR, startC, 0)]);
    const queue = [[startR, startC, 0, 0]];  // row, column, keys held, steps
    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    for (let head = 0; head < queue.length; head++) {
        const [r, c, held, steps] = queue[head];
        const arrive = steps + 1;  // the steps to any cell next to this one
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            const ch = grid[nr][nc];
            if (ch === "#") continue;
            let now = held;
            if (ch >= "a" && ch <= "z") {
                now |= 1 << (ch.charCodeAt(0) - 97);
            } else if (ch >= "A" && ch <= "Z" && ((held >> (ch.charCodeAt(0) - 65)) & 1) === 0) {
                continue;
            }
            if (now === everything) return arrive;
            const state = stateOf(nr, nc, now);
            if (!seen.has(state)) {
                seen.add(state);
                queue.push([nr, nc, now, arrive]);
            }
        }
    }
    return -1;
}

/**
 * @param {number[][]} maze
 * @param {number[]} start
 * @param {number[]} destination
 * @return {boolean}
 */
function canStopAt(maze, start, destination) {
    const rows = maze.length, cols = maze[0].length;
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    const key = (r, c) => r * cols + c;
    const seen = new Set([key(start[0], start[1])]);
    const todo = [[start[0], start[1]]];
    while (todo.length > 0) {
        const [r, c] = todo.pop();
        const ends = []; // where the four rolls from here stop
        if (r === destination[0] && c === destination[1]) return true;
        for (const [dr, dc] of dirs) {
            // Roll until the next cell is a wall. Only the last empty cell is a stop.
            let nr = r, nc = c;
            while (nr + dr >= 0 && nr + dr < rows && nc + dc >= 0 && nc + dc < cols && maze[nr + dr][nc + dc] === 0) {
                nr += dr;
                nc += dc;
            }
            ends.push([nr, nc]);
            if (!seen.has(key(nr, nc))) {
                seen.add(key(nr, nc));
                todo.push([nr, nc]);
            }
        }
    }
    return false;
}

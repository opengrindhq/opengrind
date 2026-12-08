/**
 * @param {number[][]} maze
 * @param {number[]} start
 * @param {number[]} destination
 * @return {number}
 */
function shortestDistance(maze, start, destination) {
    const rows = maze.length, cols = maze[0].length;
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    const key = (r, c) => r * cols + c;
    const best = new Map([[key(start[0], start[1]), 0]]);
    // Each entry is [distance, row, column]; a small array scan is enough for the cheapest unfinished cell.
    let heap = [[0, start[0], start[1]]];
    while (heap.length > 0) {
        let at = 0;
        for (let i = 1; i < heap.length; i++) {
            if (heap[i][0] < heap[at][0]) at = i;
        }
        const [dist, r, c] = heap[at];
        heap[at] = heap[heap.length - 1];
        heap.pop();
        if (r === destination[0] && c === destination[1]) return dist;
        if (dist > best.get(key(r, c))) continue;
        for (const [dr, dc] of dirs) {
            let nr = r, nc = c, cells = 0;
            while (nr + dr >= 0 && nr + dr < rows && nc + dc >= 0 && nc + dc < cols && maze[nr + dr][nc + dc] === 0) {
                nr += dr;
                nc += dc;
                cells++;
            }
            // A roll costs the number of cells it covers.
            const k = key(nr, nc);
            if (cells > 0 && (!best.has(k) || dist + cells < best.get(k))) {
                best.set(k, dist + cells);
                heap.push([dist + cells, nr, nc]);
            }
        }
    }
    return -1;
}

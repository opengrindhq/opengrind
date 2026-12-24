/**
 * @param {number[][]} maze
 * @param {number[]} start
 * @param {number[]} destination
 * @return {number}
 */
function shortestDistance(maze, start, destination) {
    const rows = maze.length, cols = maze[0].length;
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    const best = Array.from({ length: rows }, () => new Array(cols).fill(Infinity)); // the shortest distance found so far to each stop
    // Each entry is [distance, row, column], the smallest distance at index 0.
    const heap = [];
    const push = (entry) => {
        heap.push(entry);
        let i = heap.length - 1;
        while (i > 0) {
            const up = (i - 1) >> 1;
            if (heap[up][0] <= heap[i][0]) break;
            [heap[up], heap[i]] = [heap[i], heap[up]];
            i = up;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            while (true) {
                const left = 2 * i + 1, right = left + 1;
                let least = i;
                if (left < heap.length && heap[left][0] < heap[least][0]) least = left;
                if (right < heap.length && heap[right][0] < heap[least][0]) least = right;
                if (least === i) break;
                [heap[least], heap[i]] = [heap[i], heap[least]];
                i = least;
            }
        }
        return top;
    };
    best[start[0]][start[1]] = 0;
    push([0, start[0], start[1]]);
    while (heap.length > 0) {
        const [dist, r, c] = pop();
        const found = []; // the rolls from here that find a shorter way: the stop, cells, new total, old total
        if (r === destination[0] && c === destination[1]) return dist;
        if (dist > best[r][c]) continue; // a shorter way here was already taken
        for (const [dr, dc] of dirs) {
            let nr = r, nc = c, cells = 0;
            while (nr + dr >= 0 && nr + dr < rows && nc + dc >= 0 && nc + dc < cols && maze[nr + dr][nc + dc] === 0) {
                nr += dr;
                nc += dc;
                cells++;
            }
            const total = dist + cells; // a roll costs the number of cells it covers
            if (cells > 0 && total < best[nr][nc]) {
                found.push([nr, nc, cells, total, best[nr][nc]]);
                best[nr][nc] = total;
                push([total, nr, nc]);
            }
        }
    }
    return -1;
}

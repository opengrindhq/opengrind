/**
 * @param {number[][]} maze
 * @param {number[]} ball
 * @param {number[]} hole
 * @return {string}
 */
function shortestInstructions(maze, ball, hole) {
    const rows = maze.length, cols = maze[0].length;
    const rolls = [["d", 1, 0], ["l", 0, -1], ["r", 0, 1], ["u", -1, 0]];
    // Each route is [distance, letters, row, column]: the shorter comes first, then the smaller letters.
    const less = (a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]);
    const start = [0, "", ball[0], ball[1]];
    // The best route found so far to each cell.
    const best = Array.from({ length: rows }, () => new Array(cols).fill([Infinity, ""]));
    best[ball[0]][ball[1]] = start;
    const heap = [start]; // the first route is always at index 0
    const push = (entry) => {
        heap.push(entry);
        let i = heap.length - 1;
        while (i > 0) {
            const up = (i - 1) >> 1;
            if (!less(heap[i], heap[up])) break;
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
                if (left < heap.length && less(heap[left], heap[least])) least = left;
                if (right < heap.length && less(heap[right], heap[least])) least = right;
                if (least === i) break;
                [heap[least], heap[i]] = [heap[i], heap[least]];
                i = least;
            }
        }
        return top;
    };
    while (heap.length > 0) {
        const top = pop();
        const [dist, letters, r, c] = top;
        const found = []; // the rolls from here that find a better route: where it ends, cells, new distance and letters, old route
        if (best[r][c] !== top) continue; // a better route here replaced this one
        if (r === hole[0] && c === hole[1]) return letters;
        for (const [letter, dr, dc] of rolls) {
            let nr = r, nc = c, cells = 0;
            while (nr + dr >= 0 && nr + dr < rows && nc + dc >= 0 && nc + dc < cols && maze[nr + dr][nc + dc] === 0) {
                nr += dr;
                nc += dc;
                cells++;
                if (nr === hole[0] && nc === hole[1]) break; // the ball drops into the hole, so the roll ends here
            }
            const total = dist + cells, route = letters + letter;
            const next = [total, route, nr, nc];
            if (cells > 0 && less(next, best[nr][nc])) {
                found.push([nr, nc, cells, total, route, best[nr][nc]]);
                best[nr][nc] = next;
                push(next);
            }
        }
    }
    return "impossible";
}

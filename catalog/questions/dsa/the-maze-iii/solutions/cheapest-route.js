/**
 * @param {number[][]} maze
 * @param {number[]} ball
 * @param {number[]} hole
 * @return {string}
 */
function shortestInstructions(maze, ball, hole) {
    const rows = maze.length, cols = maze[0].length;
    const moves = [[1, 0, "d"], [0, -1, "l"], [0, 1, "r"], [-1, 0, "u"]];
    const key = (r, c) => r * cols + c;
    // Each state is {dist, letters, r, c}; the queue takes the shortest, then the smallest letters.
    const less = (a, b) => a.dist < b.dist || (a.dist === b.dist && a.letters < b.letters);
    const startState = { dist: 0, letters: "", r: ball[0], c: ball[1] };
    const best = new Map([[key(ball[0], ball[1]), startState]]);
    let heap = [startState];
    while (heap.length > 0) {
        let at = 0;
        for (let i = 1; i < heap.length; i++) {
            if (less(heap[i], heap[at])) at = i;
        }
        const cur = heap[at];
        heap[at] = heap[heap.length - 1];
        heap.pop();
        if (best.get(key(cur.r, cur.c)) !== cur) continue;
        if (cur.r === hole[0] && cur.c === hole[1]) return cur.letters;
        for (const [dr, dc, letter] of moves) {
            let nr = cur.r, nc = cur.c, cells = 0;
            while (nr + dr >= 0 && nr + dr < rows && nc + dc >= 0 && nc + dc < cols && maze[nr + dr][nc + dc] === 0) {
                nr += dr;
                nc += dc;
                cells++;
                // Rolling over the hole drops the ball in it, so the roll ends there.
                if (nr === hole[0] && nc === hole[1]) break;
            }
            if (cells === 0) continue;
            const state = { dist: cur.dist + cells, letters: cur.letters + letter, r: nr, c: nc };
            const old = best.get(key(nr, nc));
            if (!old || less(state, old)) {
                best.set(key(nr, nc), state);
                heap.push(state);
            }
        }
    }
    return "impossible";
}

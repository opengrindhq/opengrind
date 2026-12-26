/**
 * @param {number[][]} grid
 * @param {number[]} queries
 * @return {number[]}
 */
function maxPoints(grid, queries) {
    const rows = grid.length, cols = grid[0].length;
    const answer = [];
    for (const limit of queries) {
        if (grid[0][0] >= limit) {
            answer.push(0);
            continue;
        }
        const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
        seen[0][0] = true;
        const queue = [[0, 0]];
        let count = 0;
        // The front of the queue is at position count, so nothing is shifted out.
        while (count < queue.length) {
            const [r, c] = queue[count];
            count++;
            for (const [nr, nc] of [[r - 1, c], [r + 1, c], [r, c - 1], [r, c + 1]]) {
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] < limit) {
                    seen[nr][nc] = true;
                    queue.push([nr, nc]);
                }
            }
        }
        answer.push(count);
    }
    return answer;
}

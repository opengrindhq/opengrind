/**
 * @param {number[][]} grid
 * @param {number[]} queries
 * @return {number[]}
 */
function maxPoints(grid, queries) {
    const rows = grid.length, cols = grid[0].length;
    const order = queries.map((_, i) => i).sort((a, b) => queries[a] - queries[b]);
    const answer = new Array(queries.length).fill(0);
    const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
    // The edge is a binary min-heap of [value, row, col] entries, with the lowest value in front.
    const edge = [];
    const push = (item) => {
        edge.push(item);
        let i = edge.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (edge[parent][0] <= edge[i][0]) break;
            [edge[parent], edge[i]] = [edge[i], edge[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = edge[0];
        const last = edge.pop();
        if (edge.length > 0) {
            edge[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1, right = left + 1;
                let smallest = i;
                if (left < edge.length && edge[left][0] < edge[smallest][0]) smallest = left;
                if (right < edge.length && edge[right][0] < edge[smallest][0]) smallest = right;
                if (smallest === i) break;
                [edge[smallest], edge[i]] = [edge[i], edge[smallest]];
                i = smallest;
            }
        }
        return top;
    };
    seen[0][0] = true;
    push([grid[0][0], 0, 0]);
    let collected = 0;
    for (const i of order) {
        while (edge.length > 0 && edge[0][0] < queries[i]) {
            const [, r, c] = pop();
            collected++;
            for (const [nr, nc] of [[r - 1, c], [r + 1, c], [r, c - 1], [r, c + 1]]) {
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc]) {
                    seen[nr][nc] = true;
                    push([grid[nr][nc], nr, nc]);
                }
            }
        }
        answer[i] = collected;
    }
    return answer;
}

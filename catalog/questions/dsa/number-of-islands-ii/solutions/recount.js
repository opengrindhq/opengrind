/**
 * @param {number} n
 * @param {number} m
 * @param {number[][]} positions
 * @return {number[]}
 */
function countIslands(n, m, positions) {
    const land = Array.from({ length: n }, () => new Array(m).fill(false));
    const answers = [];
    for (const [r, c] of positions) {
        land[r][c] = true;
        const label = Array.from({ length: n }, () => new Array(m).fill(0)); // every count starts from nothing
        let islands = 0;
        for (let i = 0; i < n; i++) {
            for (let j = 0; j < m; j++) {
                if (!land[i][j] || label[i][j] !== 0) continue;
                islands++;
                label[i][j] = islands;
                const stack = [[i, j]];
                while (stack.length > 0) {
                    const [x, y] = stack.pop();
                    for (const [nx, ny] of [[x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]]) {
                        if (nx < 0 || nx >= n || ny < 0 || ny >= m) continue;
                        if (!land[nx][ny] || label[nx][ny] !== 0) continue;
                        label[nx][ny] = islands;
                        stack.push([nx, ny]);
                    }
                }
            }
        }
        answers.push(islands);
    }
    return answers;
}

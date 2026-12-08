/**
 * @param {number} n
 * @param {number[][]} dislikes
 * @return {boolean}
 */
function possibleBipartition(n, dislikes) {
    const graph = Array.from({length: n + 1}, () => []);
    for (const [a, b] of dislikes) {
        graph[a].push(b);
        graph[b].push(a);
    }
    const colour = new Array(n + 1).fill(-1);
    for (let start = 1; start <= n; start++) {
        if (colour[start] !== -1) {
            continue;
        }
        colour[start] = 0;
        const queue = [start];
        let head = 0;
        while (head < queue.length) {
            const person = queue[head++];
            for (const other of graph[person]) {
                if (colour[other] === -1) {
                    colour[other] = 1 - colour[person];
                    queue.push(other);
                } else if (colour[other] === colour[person]) {
                    return false;
                }
            }
        }
    }
    return true;
}

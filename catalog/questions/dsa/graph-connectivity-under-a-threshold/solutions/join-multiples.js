/**
 * @param {number} n
 * @param {number} threshold
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function areConnected(n, threshold, queries) {
    // parent[x] === x marks a root, the city that stands for its group.
    const parent = Array.from({ length: n + 1 }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    // Join each usable divisor z to its multiples: 2z, 3z, and so on up to n.
    for (let z = threshold + 1; z <= n; z++) {
        for (let m = 2 * z; m <= n; m += z) {
            const rootM = find(m), rootZ = find(z);
            parent[rootM] = rootZ;
        }
    }

    const answer = [];
    for (const [a, b] of queries) {
        const rootA = find(a), rootB = find(b);
        answer.push(rootA === rootB);
    }
    return answer;
}

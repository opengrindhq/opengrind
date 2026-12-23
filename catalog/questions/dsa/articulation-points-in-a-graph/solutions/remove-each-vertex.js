/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function findArticulationPoints(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }

    function findPieces(removed) {
        const left = new Set(adj.keys()); // vertices in no piece yet
        left.delete(removed); // -1 removes nothing
        const found = [];
        for (const start of left) { // a vertex deleted before its turn is skipped
            left.delete(start);
            const piece = [start];
            for (const here of piece) { // piece grows as it is read
                for (const to of adj[here]) {
                    if (left.delete(to)) piece.push(to);
                }
            }
            found.push(piece);
        }
        return found;
    }

    const before = findPieces(-1).length;
    const result = [];
    for (let v = 0; v < n; v++) {
        const pieces = findPieces(v);
        if (pieces.length > before) result.push(v);
    }
    return result.length > 0 ? result : [-1];
}

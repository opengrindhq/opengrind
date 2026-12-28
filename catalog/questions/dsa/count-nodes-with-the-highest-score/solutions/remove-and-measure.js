/**
 * @param {number[]} parents
 * @return {number}
 */
function countHighestScoreNodes(parents) {
    const n = parents.length;
    const neighbours = Array.from({ length: n }, () => []);
    for (let i = 1; i < n; i++) {
        neighbours[i].push(parents[i]);
        neighbours[parents[i]].push(i);
    }
    let best = 0, count = 0;
    for (let removed = 0; removed < n; removed++) {
        let score = 1;
        const sizes = [];
        // The piece each node is in: 0 until a walk reaches it, -1 for the removed node.
        const piece = new Array(n).fill(0);
        piece[removed] = -1;
        // Each neighbour of the removed node starts its own piece; the pieces never meet in a tree.
        for (const start of neighbours[removed]) {
            const number = sizes.length + 1;
            const group = [start];
            for (const x of group) {
                piece[x] = number;
                for (const y of neighbours[x]) {
                    if (piece[y] === 0) group.push(y);
                }
            }
            sizes.push(group.length);
            score *= group.length;
        }
        if (score > best) {
            best = score;
            count = 1;
        } else if (score === best) {
            count++;
        }
    }
    return count;
}

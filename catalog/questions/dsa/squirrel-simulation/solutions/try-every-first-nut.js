/**
 * @param {number} height
 * @param {number} width
 * @param {number[]} squirrel
 * @param {number[]} tree
 * @param {number[][]} nuts
 * @return {number}
 */
function minTotalMoves(height, width, squirrel, tree, nuts) {
    let best = Infinity;
    for (let first = 0; first < nuts.length; first++) {
        const moves = []; // the moves spent on each nut when nuts[first] is collected first
        for (const other of nuts) {
            const toTree = Math.abs(other[0] - tree[0]) + Math.abs(other[1] - tree[1]);
            moves.push(2 * toTree);
        }
        const nut = nuts[first];
        const walk = Math.abs(nut[0] - squirrel[0]) + Math.abs(nut[1] - squirrel[1]);
        const carry = Math.abs(nut[0] - tree[0]) + Math.abs(nut[1] - tree[1]);
        moves[first] = walk + carry;
        const total = moves.reduce((sum, cost) => sum + cost, 0);
        best = Math.min(best, total);
    }
    return best;
}

/**
 * @param {number} height
 * @param {number} width
 * @param {number[]} squirrel
 * @param {number[]} tree
 * @param {number[][]} nuts
 * @return {number}
 */
function minTotalMoves(height, width, squirrel, tree, nuts) {
    let total = 0;
    let best = Infinity;
    for (let i = 0; i < nuts.length; i++) {
        const nut = nuts[i];
        const toTree = Math.abs(nut[0] - tree[0]) + Math.abs(nut[1] - tree[1]);
        const roundTrip = 2 * toTree;
        total += roundTrip;
        // Going first swaps the trip out from the tree for the walk from the squirrel.
        const walk = Math.abs(nut[0] - squirrel[0]) + Math.abs(nut[1] - squirrel[1]);
        const change = walk - toTree;
        best = Math.min(best, change);
    }
    return total + best;
}

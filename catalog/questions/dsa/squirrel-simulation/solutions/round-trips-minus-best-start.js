/**
 * @param {number} height
 * @param {number} width
 * @param {number[]} squirrel
 * @param {number[]} tree
 * @param {number[][]} nuts
 * @return {number}
 */
function minTotalMoves(height, width, squirrel, tree, nuts) {
    let total = 0, best = Infinity;
    for (const nut of nuts) {
        const toTree = Math.abs(nut[0] - tree[0]) + Math.abs(nut[1] - tree[1]);
        total += 2 * toTree;
        const change = Math.abs(nut[0] - squirrel[0]) + Math.abs(nut[1] - squirrel[1]) - toTree;
        best = Math.min(best, change);
    }
    return total + best;
}

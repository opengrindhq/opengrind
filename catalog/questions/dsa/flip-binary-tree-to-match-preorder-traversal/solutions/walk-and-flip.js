/**
 * @param {TreeNode} root
 * @param {number[]} voyage
 * @return {number[]}
 */
function flipMatchVoyage(root, voyage) {
    const flips = [];
    let position = 0;
    const walk = (node) => {
        if (node === null) return true;
        // The walk stands at this node, so the voyage must want its value here.
        const wanted = voyage[position];
        if (node.val !== wanted) return false;
        position++;
        // Only a present left child that is not next forces a flip.
        if (node.left !== null && node.left.val !== voyage[position]) {
            flips.push(node.val);
            [node.left, node.right] = [node.right, node.left];
        }
        return walk(node.left) && walk(node.right);
    };
    if (!walk(root)) return [-1];
    return flips;
}

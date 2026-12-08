/**
 * @param {TreeNode} root
 * @param {number} node1
 * @param {number} node2
 * @return {number}
 */
function bstDistance(root, node1, node2) {
    const low = Math.min(node1, node2), high = Math.max(node1, node2);
    let split = root;
    while (!(low <= split.val && split.val <= high)) {
        split = split.val > high ? split.left : split.right;
    }
    let total = 0;
    for (const key of [low, high]) {
        let cur = split;
        while (cur.val !== key) {
            cur = key < cur.val ? cur.left : cur.right;
            total++;
        }
    }
    return total;
}

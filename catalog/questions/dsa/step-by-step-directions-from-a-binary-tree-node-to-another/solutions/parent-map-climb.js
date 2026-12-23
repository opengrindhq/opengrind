/**
 * @param {TreeNode} root
 * @param {number} startValue
 * @param {number} destValue
 * @return {string}
 */
function getDirections(root, startValue, destValue) {
    const parentOf = new Map();
    const sideOf = new Map();
    const queue = [root];
    let head = 0;
    while (head < queue.length) {
        const node = queue[head++];
        if (node.left) {
            parentOf.set(node.left.val, node.val);
            sideOf.set(node.left.val, "L");
            queue.push(node.left);
        }
        if (node.right) {
            parentOf.set(node.right.val, node.val);
            sideOf.set(node.right.val, "R");
            queue.push(node.right);
        }
    }
    const aboveStart = new Set([startValue]);
    let value = startValue;
    while (parentOf.has(value)) {
        value = parentOf.get(value);
        aboveStart.add(value);
    }
    let lca = destValue;
    let down = "";
    while (!aboveStart.has(lca)) {
        down += sideOf.get(lca);
        lca = parentOf.get(lca);
    }
    let ups = 0;
    value = startValue;
    while (value !== lca) {
        value = parentOf.get(value);
        ups++;
    }
    const walk = "U".repeat(ups) + down.split("").reverse().join("");
    return walk;
}

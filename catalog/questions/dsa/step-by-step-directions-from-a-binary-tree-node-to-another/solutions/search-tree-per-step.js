/**
 * @param {TreeNode} root
 * @param {number} startValue
 * @param {number} destValue
 * @return {string}
 */
function getDirections(root, startValue, destValue) {
    function findParent(child) {
        // Search the whole tree for the node whose child is `child`.
        const stack = [root];
        while (stack.length > 0) {
            const node = stack.pop();
            if (node.left && node.left.val === child) return [node.val, "L"];
            if (node.right && node.right.val === child) return [node.val, "R"];
            if (node.left) stack.push(node.left);
            if (node.right) stack.push(node.right);
        }
        throw new Error("value not in tree");
    }

    function pathFromRoot(value) {
        const letters = [];
        while (value !== root.val) {
            const [above, side] = findParent(value);
            value = above;
            letters.push(side);
        }
        return letters.reverse();
    }

    const up = pathFromRoot(startValue);
    const down = pathFromRoot(destValue);
    // The moves both paths begin with: down to the last node they share.
    let common = 0;
    while (common < Math.min(up.length, down.length) && up[common] === down[common]) {
        common++;
    }
    const walk = "U".repeat(up.length - common) + down.slice(common).join("");
    return walk;
}

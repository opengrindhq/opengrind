function insert(top, value) {
    const leaf = { val: value, left: null, right: null };
    if (top === null) return leaf;
    let node = top;
    while (true) {
        if (value < node.val) {
            if (node.left === null) {
                node.left = leaf;
                return top;
            }
            node = node.left;
        } else {
            if (node.right === null) {
                node.right = leaf;
                return top;
            }
            node = node.right;
        }
    }
}

function remove(root, target) {
    let parent = null, cur = root;
    while (cur.val !== target) {
        parent = cur;
        cur = target < cur.val ? cur.left : cur.right;
    }

    let replacement;
    if (cur.left === null || cur.right === null) {
        replacement = cur.left !== null ? cur.left : cur.right;
    } else {
        let above = cur, smallest = cur.right;
        while (smallest.left !== null) {
            above = smallest;
            smallest = smallest.left;
        }
        if (above === cur) {
            smallest.left = cur.left; // It keeps its own right side.
        } else {
            above.left = smallest.right;
            smallest.left = cur.left;
            smallest.right = cur.right;
        }
        replacement = smallest;
    }

    if (parent === null) return replacement;
    if (parent.left === cur) parent.left = replacement;
    else parent.right = replacement;
    return root;
}

function preorder(root) {
    const out = [];
    const stack = root !== null ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        out.push(node.val);
        if (node.right !== null) stack.push(node.right);
        if (node.left !== null) stack.push(node.left);
    }
    return out;
}

function preorderAfterDelete(values, target) {
    let tree = null;
    for (const value of values) {
        tree = insert(tree, value);
    }
    tree = remove(tree, target);
    return preorder(tree);
}

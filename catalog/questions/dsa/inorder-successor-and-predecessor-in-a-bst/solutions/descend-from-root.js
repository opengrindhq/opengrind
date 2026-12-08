function inorderNeighbors(root, key) {
    let pred = -1;
    let succ = -1;
    let node = root;
    while (node.val !== key) {
        if (key < node.val) {
            succ = node.val;
            node = node.left;
        } else {
            pred = node.val;
            node = node.right;
        }
    }
    if (node.left) {
        let cur = node.left;
        while (cur.right) cur = cur.right;
        pred = cur.val;
    }
    if (node.right) {
        let cur = node.right;
        while (cur.left) cur = cur.left;
        succ = cur.val;
    }
    return [pred, succ];
}

function preorderTraversal(root) {
    const out = [];
    let cur = root;
    while (cur) {
        if (!cur.left) {
            out.push(cur.val);
            cur = cur.right;
        } else {
            let pred = cur.left;
            while (pred.right && pred.right !== cur) pred = pred.right;
            if (!pred.right) {
                out.push(cur.val);
                pred.right = cur;
                cur = cur.left;
            } else {
                pred.right = null;
                cur = cur.right;
            }
        }
    }
    return out;
}

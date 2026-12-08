function preorderAfterDelete(values, target) {
    let root = null;
    for (const v of values) {
        const node = { val: v, left: null, right: null };
        if (root === null) {
            root = node;
            continue;
        }
        let cur = root;
        while (true) {
            if (v < cur.val) {
                if (cur.left === null) { cur.left = node; break; }
                cur = cur.left;
            } else {
                if (cur.right === null) { cur.right = node; break; }
                cur = cur.right;
            }
        }
    }
    let parent = null, cur = root;
    while (cur.val !== target) {
        parent = cur;
        cur = target < cur.val ? cur.left : cur.right;
    }
    let replacement;
    if (cur.left === null || cur.right === null) {
        replacement = cur.left !== null ? cur.left : cur.right;
    } else {
        let up = cur, s = cur.right;
        while (s.left !== null) {
            up = s;
            s = s.left;
        }
        if (up === cur) {
            s.left = cur.left;
        } else {
            up.left = s.right;
            s.left = cur.left;
            s.right = cur.right;
        }
        replacement = s;
    }
    if (parent === null) root = replacement;
    else if (parent.left === cur) parent.left = replacement;
    else parent.right = replacement;
    const out = [];
    const stack = root !== null ? [root] : [];
    while (stack.length > 0) {
        const n = stack.pop();
        out.push(n.val);
        if (n.right !== null) stack.push(n.right);
        if (n.left !== null) stack.push(n.left);
    }
    return out;
}

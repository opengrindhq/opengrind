function connect(root) {
    let start = root;
    while (start) {
        let first = null, prev = null;
        for (let node = start; node; node = node.next) {
            for (const child of [node.left, node.right]) {
                if (!child) continue;
                if (prev) prev.next = child;
                else first = child;
                prev = child;
            }
        }
        start = first;
    }
    return root;
}

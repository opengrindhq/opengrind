function countUniformDiagonals(root) {
    let count = 0;
    const starts = root ? [root] : [];
    while (starts.length > 0) {
        const start = starts.pop();
        let uniform = true;
        let length = 0;
        for (let node = start; node; node = node.right) {
            length++;
            if (node.val !== start.val) uniform = false;
            if (node.left) starts.push(node.left);
        }
        if (uniform && length >= 2) count++;
    }
    return count;
}

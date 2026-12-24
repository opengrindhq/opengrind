function treeFromString(s) {
    // Builds the subtree that text describes.
    function build(text) {
        if (text === "") return null;
        let valueEnd = text.length;
        const groups = []; // The text inside each outer pair, left side first.
        let depth = 0;
        let start = 0;
        for (let k = 0; k < text.length; k++) {
            const c = text[k];
            if (c === "(") {
                if (depth === 0) {
                    if (groups.length === 0) valueEnd = k;
                    start = k + 1;
                }
                depth += 1;
            } else if (c === ")") {
                depth -= 1;
                // Back to depth 0: this parenthesis matches the one that opened the group.
                if (depth === 0) groups.push(text.slice(start, k));
            }
        }
        const node = new TreeNode(Number(text.slice(0, valueEnd)), null, null);
        for (let g = 0; g < groups.length; g++) {
            const side = g === 0 ? "left" : "right";
            const child = build(groups[g]);
            if (side === "left") node.left = child;
            else node.right = child;
        }
        return node;
    }
    return build(s);
}

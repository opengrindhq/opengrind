function treeToString(root) {
    // A string item is plain text to write; a node item is written out in its place.
    const out = [];
    const todo = [root];
    while (todo.length > 0) {
        const item = todo.pop();
        if (typeof item === "string") {
            out.push(item);
            continue;
        }
        out.push(String(item.val));
        const parts = [];
        if (item.left) parts.push("(", item.left, ")");
        else if (item.right) parts.push("()");
        if (item.right) parts.push("(", item.right, ")");
        for (let i = parts.length - 1; i >= 0; i--) todo.push(parts[i]);
    }
    return out.join("");
}

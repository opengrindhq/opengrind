function preorder(root) {
    if (!root) return [];
    let result = [root.val];
    for (const child of root.children) {
        const part = preorder(child);
        // A join builds a new array, so everything in result is copied again.
        result = result.concat(part);
    }
    return result;
}

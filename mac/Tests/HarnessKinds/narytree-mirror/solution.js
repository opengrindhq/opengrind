function mirror(root) {
    if (root !== null) {
        root.children.reverse();
        for (const c of root.children) mirror(c);
    }
    return root;
}

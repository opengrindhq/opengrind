function containsValue(tree, x) {
    if (x === -1) return false;
    for (const v of tree) {
        if (v === x) return true;
    }
    return false;
}

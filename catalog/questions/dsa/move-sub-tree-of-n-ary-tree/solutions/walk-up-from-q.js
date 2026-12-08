function moveSubtree(parent, p, q) {
    const result = parent.slice();
    let inside = false;
    for (let node = q; node !== -1; node = parent[node]) {
        if (node === p) {
            inside = true;
            break;
        }
    }
    if (!inside) {
        result[p] = q;
    } else {
        result[q] = parent[p];
        result[p] = q;
    }
    return result;
}

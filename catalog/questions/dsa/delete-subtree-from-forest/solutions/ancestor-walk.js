function deleteSubtree(parents, target) {
    const kept = [];
    for (let i = 0; i < parents.length; i++) {
        let node = i;
        let doomed = false;
        while (node !== -1) {
            if (node === target) {
                doomed = true;
                break;
            }
            node = parents[node];
        }
        if (!doomed) kept.push(i);
    }
    return kept;
}

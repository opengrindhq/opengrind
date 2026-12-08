function countPathToTarget(parents, target) {
    let count = 1;
    let node = target;
    while (parents[node] !== -1) {
        count++;
        node = parents[node];
    }
    return count;
}

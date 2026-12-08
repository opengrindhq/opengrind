function countTurns(root, source, destination) {
    const parent = new Map();
    const side = new Map();
    const todo = [root];
    while (todo.length > 0) {
        const node = todo.pop();
        if (node.left) {
            parent.set(node.left.val, node.val);
            side.set(node.left.val, 'L');
            todo.push(node.left);
        }
        if (node.right) {
            parent.set(node.right.val, node.val);
            side.set(node.right.val, 'R');
            todo.push(node.right);
        }
    }
    const aboveSource = new Set([source]);
    let node = source;
    while (parent.has(node)) {
        node = parent.get(node);
        aboveSource.add(node);
    }
    const destLabels = [];
    node = destination;
    while (!aboveSource.has(node)) {
        destLabels.push(side.get(node));
        node = parent.get(node);
    }
    const meet = node;
    const path = [];
    node = source;
    while (node !== meet) {
        path.push(side.get(node));
        node = parent.get(node);
    }
    for (let i = destLabels.length - 1; i >= 0; i--) path.push(destLabels[i]);
    let turns = 0;
    for (let i = 1; i < path.length; i++) {
        if (path[i] !== path[i - 1]) turns++;
    }
    return turns;
}

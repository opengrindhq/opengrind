function countTurns(root, source, destination) {
    const parent = new Map();
    const side = new Map();
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.left) {
            parent.set(node.left.val, node.val);
            side.set(node.left.val, 'L');
            stack.push(node.left);
        }
        if (node.right) {
            parent.set(node.right.val, node.val);
            side.set(node.right.val, 'R');
            stack.push(node.right);
        }
    }

    // Every node from source up to the root, source included.
    let value = source;
    const aboveSource = new Set([value]);
    while (parent.has(value)) {
        value = parent.get(value);
        aboveSource.add(value);
    }

    // Climb from destination to the first node that is also above source.
    let meet = destination;
    const destLabels = [];
    while (!aboveSource.has(meet)) {
        const label = side.get(meet);
        meet = parent.get(meet);
        destLabels.push(label);
    }

    value = source;
    const sourceLabels = [];
    while (value !== meet) {
        const label = side.get(value);
        value = parent.get(value);
        sourceLabels.push(label);
    }

    // The path climbs with sourceLabels, then goes down with destLabels reversed.
    const path = sourceLabels.concat(destLabels.reverse());
    let turns = 0;
    for (let i = 1; i < path.length; i++) {
        const before = path[i - 1];
        const after = path[i];
        if (before !== after) turns++;
    }
    return turns;
}

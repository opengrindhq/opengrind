function countTurns(root, source, destination) {
    function findParent(child) {
        // Search from the root, level by level, for the node whose child is `child`.
        const nodes = [root];
        for (const node of nodes) {
            if (node.left) {
                if (node.left.val === child) return [node.val, 'L'];
                nodes.push(node.left);
            }
            if (node.right) {
                if (node.right.val === child) return [node.val, 'R'];
                nodes.push(node.right);
            }
        }
        throw new Error('value not in tree');
    }

    function climbToRoot(value) {
        const labels = [];
        while (value !== root.val) {
            const [above, label] = findParent(value);
            value = above;
            labels.push(label);
        }
        return labels;
    }

    const sourceLabels = climbToRoot(source);
    const destLabels = climbToRoot(destination);

    // Both climbs end with the same labels once they are on the same nodes. Count those.
    let shared = 0;
    while (shared < Math.min(sourceLabels.length, destLabels.length) &&
           sourceLabels[sourceLabels.length - 1 - shared] === destLabels[destLabels.length - 1 - shared]) {
        shared++;
    }

    // The path climbs from source, then goes down to destination, without the shared part.
    const goingUp = sourceLabels.slice(0, sourceLabels.length - shared);
    const goingDown = destLabels.slice(0, destLabels.length - shared).reverse();
    const path = goingUp.concat(goingDown);
    let turns = 0;
    for (let i = 1; i < path.length; i++) {
        if (path[i] !== path[i - 1]) turns++;
    }
    return turns;
}

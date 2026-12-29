function leavesSameLevel(values) {
    const n = values.length;
    const reals = [];
    for (let j = 0; j < n; j++) {
        if (values[j] !== -1) reals.push(j);
    }
    const depth = [0];
    for (let k = 1; k < reals.length; k++) {
        const j = reals[k];
        const parent = Math.floor((j - 1) / 2);
        depth.push(depth[parent] + 1);
    }
    const leafDepths = new Set();
    for (let k = 0; k < reals.length; k++) {
        const left = 2 * k + 1, right = 2 * k + 2;
        const noLeft = left >= n || values[left] === -1;
        const noRight = right >= n || values[right] === -1;
        const isLeaf = noLeft && noRight;
        if (isLeaf) leafDepths.add(depth[k]);
    }
    return leafDepths.size === 1;
}

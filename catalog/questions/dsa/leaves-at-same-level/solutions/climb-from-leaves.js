function leavesSameLevel(values) {
    const n = values.length;
    const reals = [];
    for (let j = 0; j < n; j++) {
        if (values[j] !== -1) reals.push(j);
    }
    const leafDepths = new Set();
    for (let k = 0; k < reals.length; k++) {
        const left = 2 * k + 1, right = 2 * k + 2;
        const noLeft = left >= n || values[left] === -1;
        const noRight = right >= n || values[right] === -1;
        const isLeaf = noLeft && noRight;
        if (isLeaf) {
            const leaf = reals[k];
            let entry = leaf;
            let steps = 0;
            while (entry !== 0) {
                const parent = Math.floor((entry - 1) / 2);
                entry = reals[parent];
                steps++;
            }
            leafDepths.add(steps);
        }
    }
    return leafDepths.size === 1;
}

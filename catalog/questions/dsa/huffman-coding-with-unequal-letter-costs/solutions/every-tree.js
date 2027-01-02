/**
 * @param {number[]} probs
 * @return {number}
 */
function minExpectedTime(probs) {
    const n = probs.length;
    const p = [...probs].sort((x, y) => y - x);
    let best = Infinity;
    const leaves = [{ code: "", time: 0 }];

    // The likeliest symbol takes the quickest code, and so on down.
    const price = () => {
        const quickest = [...leaves].sort((x, y) => x.time - y.time);
        let cost = 0;
        for (let i = 0; i < n; i++) cost += p[i] * quickest[i].time;
        best = Math.min(best, cost);
    };

    // Leaves before i are settled. Leaf i stays a leaf, or splits into an A child and a B child.
    const grow = (i) => {
        if (i === leaves.length) {
            if (i === n) price();
            return;
        }
        grow(i + 1);
        if (leaves.length < n) {
            const leaf = leaves[i];
            const a = { code: leaf.code + "A", time: leaf.time + 1 };
            const b = { code: leaf.code + "B", time: leaf.time + 2 };
            leaves.splice(i, 1, a, b);
            grow(i);
            leaves.splice(i, 2, leaf);
        }
    };

    grow(0);
    return Math.round(best * 100000) / 100000;
}

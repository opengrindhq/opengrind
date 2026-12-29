function maxDepth(arr) {
    const makeNode = (val) => ({ val, left: null, right: null });
    const root = makeNode(arr[0]);
    let best = 1;
    for (let i = 1; i < arr.length; i++) {
        const x = arr[i];
        let below = root, d = 1;
        while (below) {
            const cur = below;
            d++;
            if (x < cur.val) {
                below = cur.left;
                if (!below) cur.left = makeNode(x);
            } else {
                below = cur.right;
                if (!below) cur.right = makeNode(x);
            }
        }
        best = Math.max(best, d);
    }
    return best;
}

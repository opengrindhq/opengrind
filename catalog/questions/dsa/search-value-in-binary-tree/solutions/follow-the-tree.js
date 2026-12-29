function containsValue(tree, x) {
    const queue = [0];
    let head = 0;
    let nextEntry = 1;
    while (head < queue.length) {
        const i = queue[head++];
        const value = tree[i];
        if (value === x) return true;
        const left = nextEntry;
        const right = nextEntry + 1;
        nextEntry += 2;
        for (const child of [left, right]) {
            if (child < tree.length && tree[child] !== -1) queue.push(child);
        }
    }
    return false;
}

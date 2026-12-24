function validateBinaryTreeNodes(n, leftChild, rightChild) {
    const parentCount = new Array(n).fill(0);
    for (let parent = 0; parent < n; parent++) {
        for (const child of [leftChild[parent], rightChild[parent]]) {
            if (child !== -1) parentCount[child]++;
        }
    }
    const roots = [];
    for (let i = 0; i < n; i++) {
        if (parentCount[i] > 1) return false;
        if (parentCount[i] === 0) roots.push(i);
    }
    if (roots.length !== 1) return false;
    const root = roots[0];
    const stack = [root];
    let reached = 0;
    while (stack.length > 0) {
        const node = stack.pop();
        reached++;
        for (const child of [leftChild[node], rightChild[node]]) {
            if (child !== -1) stack.push(child);
        }
    }
    return reached === n;
}

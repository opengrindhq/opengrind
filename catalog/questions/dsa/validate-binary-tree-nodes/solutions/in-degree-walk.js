function validateBinaryTreeNodes(n, leftChild, rightChild) {
    const parents = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        if (leftChild[i] !== -1) parents[leftChild[i]]++;
        if (rightChild[i] !== -1) parents[rightChild[i]]++;
    }
    let root = -1, roots = 0;
    for (let i = 0; i < n; i++) {
        if (parents[i] > 1) return false;
        if (parents[i] === 0) {
            root = i;
            roots++;
        }
    }
    if (roots !== 1) return false;
    const stack = [root];
    let seen = 0;
    while (stack.length > 0) {
        const node = stack.pop();
        seen++;
        if (leftChild[node] !== -1) stack.push(leftChild[node]);
        if (rightChild[node] !== -1) stack.push(rightChild[node]);
    }
    return seen === n;
}

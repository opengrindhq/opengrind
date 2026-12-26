function diagonalTraversal(root) {
    if (!root) return [];
    const buckets = new Map();
    const queue = [[root, 0]];
    let head = 0;
    while (head < queue.length) {
        const [node, diagonal] = queue[head];
        head++;
        if (!buckets.has(diagonal)) buckets.set(diagonal, []);
        buckets.get(diagonal).push(node.val);
        if (node.left) queue.push([node.left, diagonal + 1]);
        if (node.right) queue.push([node.right, diagonal]);
    }
    const numbers = [...buckets.keys()].sort((a, b) => a - b);
    const result = [];
    for (const number of numbers) {
        for (const value of buckets.get(number)) result.push(value);
    }
    return result;
}

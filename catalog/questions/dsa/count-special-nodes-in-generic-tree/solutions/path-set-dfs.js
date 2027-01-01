function countSpecialNodes(encoding) {
    const values = [encoding[0]];
    const children = [[]];
    const queue = [0];
    let pos = 1;
    for (let head = 0; head < queue.length; head++) {
        const node = queue[head];
        const k = encoding[pos++];
        for (let j = 0; j < k; j++) {
            values.push(encoding[pos++]);
            children.push([]);
            const child = values.length - 1;
            children[node].push(child);
            queue.push(child);
        }
    }
    let count = 0;
    const path = new Set();
    const stack = [0];
    while (stack.length > 0) {
        const item = stack.pop();
        if (item < 0) {
            const node = ~item;
            path.delete(values[node]);
            continue;
        }
        const v = values[item];
        if (path.has(v)) continue;
        path.add(v);
        count++;
        stack.push(~item);
        for (const c of children[item]) stack.push(c);
    }
    return count;
}

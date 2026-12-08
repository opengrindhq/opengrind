function greatestToRight(head) {
    const values = [];
    for (let node = head; node; node = node.next) values.push(node.val);
    const result = new Array(values.length).fill(-1);
    let running = -1;
    for (let i = values.length - 1; i >= 0; i--) {
        result[i] = running;
        running = Math.max(running, values[i]);
    }
    return result;
}

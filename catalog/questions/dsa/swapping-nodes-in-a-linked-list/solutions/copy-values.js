function swapNodes(head, k) {
    let node = head;
    const values = [];
    while (node !== null) {
        values.push(node.val);
        node = node.next;
    }
    const front = k - 1;
    const back = values.length - k;
    const tmp = values[front];
    values[front] = values[back];
    values[back] = tmp;
    node = head;
    for (const value of values) {
        node.val = value;
        node = node.next;
    }
    return head;
}

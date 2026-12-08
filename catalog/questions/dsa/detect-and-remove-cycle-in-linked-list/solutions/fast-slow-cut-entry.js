function removeCycle(values, pos) {
    const n = values.length;
    const nodes = values.map((v) => ({ val: v, next: null }));
    for (let i = 0; i + 1 < n; i++) nodes[i].next = nodes[i + 1];
    if (pos >= 0) nodes[n - 1].next = nodes[pos];
    const head = nodes[0];
    let slow = head, fast = head;
    while (fast !== null && fast.next !== null) {
        slow = slow.next;
        fast = fast.next.next;
        if (slow === fast) {
            let entry = head, meet = slow;
            while (entry !== meet) {
                entry = entry.next;
                meet = meet.next;
            }
            let tail = entry;
            while (tail.next !== entry) tail = tail.next;
            tail.next = null;
            break;
        }
    }
    const result = [];
    let node = head;
    for (let i = 0; i < n; i++) {
        result.push(node.val);
        node = node.next;
    }
    return result;
}

function insertSumEveryK(head, k) {
    const values = [];
    let node = head;
    while (node) {
        values.push(node.val);
        node = node.next;
    }
    const out = [];
    for (let start = 0; start < values.length; start += k) {
        const end = Math.min(start + k, values.length);  // the last group may be shorter
        let total = 0;
        for (let i = start; i < end; i++) {
            total += values[i];
            out.push(values[i]);
        }
        out.push(total);
    }
    let first = null;
    for (let i = out.length - 1; i >= 0; i--) {
        first = new ListNode(out[i], first);
    }
    return first;
}

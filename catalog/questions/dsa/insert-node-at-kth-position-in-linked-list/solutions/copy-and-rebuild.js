function insertAtK(head, value, k) {
    const values = [];
    let cur = head;
    while (cur !== null) {
        values.push(cur.val);
        cur = cur.next;
    }
    values.splice(k, 0, value);
    let rebuilt = null;
    for (let i = values.length - 1; i >= 0; i--) rebuilt = new ListNode(values[i], rebuilt);
    return rebuilt;
}

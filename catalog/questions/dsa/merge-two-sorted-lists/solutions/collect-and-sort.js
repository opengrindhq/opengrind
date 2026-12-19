function mergeTwoLists(list1, list2) {
    const values = [];
    let node = list1;
    while (node) {
        values.push(node.val);
        node = node.next;
    }
    node = list2;
    while (node) {
        values.push(node.val);
        node = node.next;
    }
    values.sort((a, b) => a - b);
    let head = null;
    for (let i = values.length - 1; i >= 0; i--) {
        const v = values[i];
        head = new ListNode(v, head);
    }
    return head;
}

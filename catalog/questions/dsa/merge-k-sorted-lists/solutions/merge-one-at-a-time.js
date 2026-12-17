function mergeTwo(a, b) {
    const dummy = new ListNode(0);
    let tail = dummy;
    while (a !== null && b !== null) {
        if (a.val <= b.val) {
            tail.next = a;
            a = a.next;
        } else {
            tail.next = b;
            b = b.next;
        }
        tail = tail.next;
    }
    tail.next = a !== null ? a : b; // one list is used up: the other is already in order
    return dummy.next;
}

function mergeKLists(lists) {
    let result = null;
    for (const head of lists) {
        result = mergeTwo(result, head);
    }
    return result;
}

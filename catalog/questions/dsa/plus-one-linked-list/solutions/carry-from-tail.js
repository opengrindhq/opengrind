function plusOne(head) {
    const dummy = new ListNode(0, head);
    let lastNotNine = dummy;
    for (let node = dummy; node; node = node.next) {
        if (node.val !== 9) lastNotNine = node;
    }
    lastNotNine.val += 1;
    for (let node = lastNotNine.next; node; node = node.next) {
        node.val = 0;
    }
    return dummy.val === 1 ? dummy : dummy.next;
}

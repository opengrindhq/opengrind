/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function doubleIt(head) {
    head = reverse(head);
    let carry = 0;
    let last = null;
    for (let node = head; node !== null; node = node.next) {
        const digit = node.val;
        const total = 2 * digit + carry;
        node.val = total % 10;
        carry = Math.floor(total / 10);
        last = node;
    }
    if (carry > 0) {
        const extra = new ListNode(carry);
        last.next = extra;
    }
    return reverse(head);
}

function reverse(node) {
    let prev = null;
    while (node !== null) {
        const next = node.next;
        node.next = prev;
        prev = node;
        node = next;
    }
    return prev;
}

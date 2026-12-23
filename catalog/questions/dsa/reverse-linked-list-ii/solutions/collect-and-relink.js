/**
 * @param {ListNode} head
 * @param {number} left
 * @param {number} right
 * @return {ListNode}
 */
function reverseBetween(head, left, right) {
    const values = [];
    for (let node = head; node !== null; node = node.next) {
        values.push(node.val);
    }
    const piece = values.slice(left - 1, right);
    values.splice(left - 1, piece.length, ...piece.reverse());
    const dummy = new ListNode(0);
    let tail = dummy;
    for (const value of values) {
        tail.next = new ListNode(value);
        tail = tail.next;
    }
    return dummy.next;
}

/**
 * @param {ListNode} head
 * @param {number} k
 * @return {ListNode}
 */
function reverseKGroup(head, k) {
    const values = [];
    for (let node = head; node !== null; node = node.next) {
        values.push(node.val);
    }
    // Stop at the last start with k values from it to the end: a short block is never turned.
    for (let start = 0; start + k <= values.length; start += k) {
        const end = start + k;
        const turned = values.slice(start, end).reverse();
        values.splice(start, k, ...turned);
    }
    const dummy = new ListNode(0);
    let tail = dummy;
    for (const value of values) {
        tail.next = new ListNode(value);
        tail = tail.next;
    }
    return dummy.next;
}

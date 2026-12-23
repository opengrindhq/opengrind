/**
 * @param {ListNode} l1
 * @param {ListNode} l2
 * @return {ListNode}
 */
function addTwoNumbers(l1, l2) {
    const dummy = new ListNode(0);
    let tail = dummy;
    let carry = 0;
    while (l1 || l2 || carry) {
        let total = carry;
        if (l1) {
            total += l1.val;
            l1 = l1.next;
        }
        if (l2) {
            total += l2.val;
            l2 = l2.next;
        }
        carry = Math.floor(total / 10);
        const digit = total % 10;
        tail.next = new ListNode(digit);
        tail = tail.next;
    }
    return dummy.next;
}

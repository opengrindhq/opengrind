/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function doubleIt(head) {
    const digits = [];
    for (let node = head; node !== null; node = node.next) digits.push(node.val);
    let carry = 0;
    let result = null;
    // Walk from the last digit to the first, so each carry lands on the digit before it.
    for (let i = digits.length - 1; i >= 0; i--) {
        const digit = digits[i];
        const total = 2 * digit + carry;
        carry = Math.floor(total / 10);
        result = new ListNode(total % 10, result);
    }
    if (carry > 0) result = new ListNode(carry, result);
    return result;
}

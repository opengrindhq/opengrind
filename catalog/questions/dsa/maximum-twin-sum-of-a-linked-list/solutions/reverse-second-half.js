/**
 * @param {ListNode} head
 * @return {number}
 */
function pairSum(head) {
    // A slow pointer stops at the start of the second half when the fast pointer reaches the end.
    let slow = head, fast = head;
    while (fast && fast.next) {
        slow = slow.next;
        fast = fast.next.next;
    }
    // Reverse the second half in place.
    let prev = null;
    let node = slow;
    while (node) {
        const next = node.next; // save the rest of the list before turning the link
        node.next = prev;
        prev = node;
        node = next;
    }
    // Walk the first half and the reversed second half together.
    let best = 0;
    let first = head, second = prev;
    while (second) {
        const pair = first.val + second.val;
        best = Math.max(best, pair);
        first = first.next;
        second = second.next;
    }
    return best;
}

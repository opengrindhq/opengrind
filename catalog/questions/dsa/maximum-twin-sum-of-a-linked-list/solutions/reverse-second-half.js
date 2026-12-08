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
    while (slow) {
        const next = slow.next;
        slow.next = prev;
        prev = slow;
        slow = next;
    }
    // Walk the first half and the reversed second half together.
    let best = 0;
    let first = head, second = prev;
    while (second) {
        best = Math.max(best, first.val + second.val);
        first = first.next;
        second = second.next;
    }
    return best;
}

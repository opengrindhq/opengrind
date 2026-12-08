/**
 * @param {ListNode} head
 * @return {boolean}
 */
function isPalindrome(head) {
    let slow = head, fast = head;
    while (fast && fast.next) {
        slow = slow.next;
        fast = fast.next.next;
    }
    let prev = null, node = slow;
    while (node) {
        const nxt = node.next;
        node.next = prev;
        prev = node;
        node = nxt;
    }
    let left = head, right = prev;
    while (right) {
        if (left.val !== right.val) return false;
        left = left.next;
        right = right.next;
    }
    return true;
}

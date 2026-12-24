/**
 * @param {ListNode} head
 * @return {TreeNode}
 */
function sortedListToBst(head) {
    // Build from the list nodes from start up to, but not including, stop.
    function build(start, stop) {
        if (start === stop) {
            return null;
        }
        let slow = start;
        let fast = start;
        while (fast !== stop && fast.next !== stop) {
            slow = slow.next;
            fast = fast.next.next;
        }
        const middle = slow;
        const left = build(start, middle);
        const right = build(middle.next, stop);
        return new TreeNode(middle.val, left, right);
    }

    return build(head, null);
}

/**
 * @param {ListNode} head
 * @param {number} m
 * @param {number} n
 * @return {ListNode}
 */
function deleteNodes(head, m, n) {
    let node = head;
    while (node) {
        // Walk to the last of the next m nodes to keep.
        let kept = 1;
        while (kept < m && node.next) {
            node = node.next;
            kept++;
        }
        // Link that node past the next n nodes. The next round starts where the link lands.
        let cut = node.next;
        for (let i = 0; i < n && cut; i++) {
            cut = cut.next;
        }
        node.next = cut;
        node = cut;
    }
    return head;
}

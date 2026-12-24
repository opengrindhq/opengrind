/**
 * @param {ListNode} head
 * @param {number} k
 * @return {ListNode[]}
 */
function splitListToParts(head, k) {
    const parts = [];
    let node = head;
    for (let i = 0; i < k; i++) {
        // Count what is left, then take its rounded-up share over the parts still to cut.
        let remaining = 0;
        for (let probe = node; probe; probe = probe.next) {
            remaining++;
        }
        const size = Math.ceil(remaining / (k - i));
        if (size === 0) {
            parts.push(null);
            continue;
        }
        const part = node;
        for (let step = 0; step < size - 1; step++) {
            node = node.next;
        }
        const following = node.next;
        node.next = null;
        node = following;
        parts.push(part);
    }
    return parts;
}

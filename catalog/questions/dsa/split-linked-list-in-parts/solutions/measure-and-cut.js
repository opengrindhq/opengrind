/**
 * @param {ListNode} head
 * @param {number} k
 * @return {ListNode[]}
 */
function splitListToParts(head, k) {
    let length = 0;
    for (let node = head; node; node = node.next) {
        length++;
    }
    const base = Math.floor(length / k);
    const extra = length % k;
    const parts = [];
    let node = head;
    for (let i = 0; i < k; i++) {
        const size = base + (i < extra ? 1 : 0);
        if (size === 0) {
            parts.push(null);
            continue;
        }
        const part = node;
        for (let step = 0; step < size - 1; step++) {
            node = node.next;
        }
        // Cut the list after this part's last node and continue from the next one.
        const following = node.next;
        node.next = null;
        node = following;
        parts.push(part);
    }
    return parts;
}

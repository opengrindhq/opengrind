/**
 * @param {ListNode} head
 * @param {number} k
 * @return {ListNode}
 */
function reverseKGroup(head, k) {
    const dummy = new ListNode(0);
    dummy.next = head;
    let groupPrev = dummy;
    for (;;) {
        // Walk k nodes ahead; if the walk runs out, the block is short and stays as it is.
        let kth = groupPrev;
        for (let i = 0; i < k; i++) {
            kth = kth.next;
            if (kth === null) return dummy.next;
        }
        const groupNext = kth.next;
        // Turn the block around. Its first node is groupPrev.next, and it ends at kth.
        let prev = groupNext;
        let cur = groupPrev.next;
        while (cur !== groupNext) {
            const nxt = cur.next;
            cur.next = prev;
            prev = cur;
            cur = nxt;
        }
        const first = groupPrev.next;
        groupPrev.next = kth;
        groupPrev = first;
    }
}

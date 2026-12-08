function deleteMaxNode(head) {
    let best = head;
    let bestPrev = null;
    let prev = null;
    for (let cur = head; cur; cur = cur.next) {
        if (cur.val > best.val) {
            best = cur;
            bestPrev = prev;
        }
        prev = cur;
    }
    if (bestPrev === null) {
        return head.next;
    }
    bestPrev.next = best.next;
    return head;
}

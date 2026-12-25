function removeZeroSumSublists(head) {
    const dummy = new ListNode(0, head);
    let changed = true;
    while (changed) {
        changed = false;
        let node = dummy;
        while (node !== null && !changed) {
            let total = 0;
            let probe = node.next;
            while (probe !== null) {
                total += probe.val;
                if (total === 0) {
                    node.next = probe.next;
                    changed = true;
                    break;
                }
                probe = probe.next;
            }
            node = node.next;
        }
    }
    return dummy.next;
}

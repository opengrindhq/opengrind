function reverseBlocks(head, blocks) {
    const dummy = new ListNode(0, head);
    let prev = dummy;
    for (const size of blocks) {
        const first = prev.next;
        if (first === null) break;
        let end = first;
        let count = 0;
        while (end !== null && count < size) {
            end = end.next;
            count++;
        }
        const lastBlock = count < size;
        let cur = first;
        let revPrev = end;
        for (let i = 0; i < count; i++) {
            const nxt = cur.next;
            cur.next = revPrev;
            revPrev = cur;
            cur = nxt;
        }
        prev.next = revPrev;
        prev = first;
        if (lastBlock) break;
    }
    return dummy.next;
}

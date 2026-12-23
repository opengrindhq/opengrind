function sortListByValue(head) {
    let sortedHead = null;
    let node = head;
    while (node) {
        const following = node.next;
        if (!sortedHead || node.val < sortedHead.val) {
            node.next = sortedHead;
            sortedHead = node;
        } else {
            let cur = sortedHead;
            while (cur.next && cur.next.val <= node.val) cur = cur.next;
            node.next = cur.next;
            cur.next = node;
        }
        node = following;
    }
    return sortedHead;
}

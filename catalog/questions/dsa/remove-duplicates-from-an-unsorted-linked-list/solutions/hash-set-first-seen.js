function removeDuplicates(head) {
    const seen = new Set();
    let prev = null;
    let cur = head;
    while (cur) {
        if (seen.has(cur.val)) {
            prev.next = cur.next;
        } else {
            seen.add(cur.val);
            prev = cur;
        }
        cur = cur.next;
    }
    return head;
}

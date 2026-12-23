function rotateRight(head, k) {
    for (let shift = 0; shift < k; shift++) {
        if (head === null || head.next === null) return head;
        let prev = null;
        let tail = head;
        while (tail.next !== null) {
            prev = tail;
            tail = tail.next;
        }
        prev.next = null;
        tail.next = head;
        head = tail;
    }
    return head;
}

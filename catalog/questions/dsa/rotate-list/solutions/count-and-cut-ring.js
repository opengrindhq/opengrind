function rotateRight(head, k) {
    if (head === null || head.next === null) return head;
    let length = 1;
    let tail = head;
    while (tail.next !== null) {
        tail = tail.next;
        length++;
    }
    const shift = k % length;
    if (shift === 0) return head;
    let newTail = head;
    for (let i = 0; i < length - shift - 1; i++) {
        newTail = newTail.next;
    }
    const newHead = newTail.next;
    newTail.next = null;
    tail.next = head;
    return newHead;
}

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
    const steps = length - shift - 1;
    let newTail = head;
    for (let step = 1; step <= steps; step++) {
        newTail = newTail.next;
    }
    const newHead = newTail.next;
    newTail.next = null;
    tail.next = head;
    return newHead;
}

function moveKthFromEnd(head, k) {
    let node = head;
    let length = 0;
    while (node !== null) {
        length++;
        node = node.next;
    }
    const front = length - k;  // how many nodes stand in front of the one to move
    if (front === 0) return head;  // it is already first
    let prev = head;
    let place = 1;  // prev is this many nodes from the start
    while (place < front) {
        prev = prev.next;
        place++;
    }
    const target = prev.next;
    prev.next = target.next;
    target.next = head;
    head = target;
    return head;
}

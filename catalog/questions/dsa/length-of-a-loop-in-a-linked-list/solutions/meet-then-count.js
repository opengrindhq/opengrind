function loopLength(head) {
    let slow = head;
    let fast = head;
    while (fast && fast.next) {
        slow = slow.next;
        fast = fast.next.next;
        if (slow === fast) {
            let length = 1;
            for (let node = slow.next; node !== slow; node = node.next) {
                length++;
            }
            return length;
        }
    }
    return 0;
}

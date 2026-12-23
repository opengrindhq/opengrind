def rotate_right(head, k):
    if head is None or head.next is None:
        return head
    length = 1
    tail = head
    while tail.next:
        tail = tail.next
        length += 1
    shift = k % length
    if shift == 0:
        return head
    steps = length - shift - 1
    new_tail = head
    for step in range(1, steps + 1):
        new_tail = new_tail.next
    new_head = new_tail.next
    new_tail.next = None
    tail.next = head
    return new_head

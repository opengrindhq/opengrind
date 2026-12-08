def rotate_right(head, k):
    # Wrong on purpose: takes the length away once, so a shift of more than two laps is not reduced.
    if head is None or head.next is None:
        return head
    length = 1
    tail = head
    while tail.next:
        tail = tail.next
        length += 1
    shift = k
    if shift >= length:
        shift -= length
    if shift == 0:
        return head
    new_tail = head
    for _ in range(length - shift - 1):
        new_tail = new_tail.next
    new_head = new_tail.next
    new_tail.next = None
    tail.next = head
    return new_head

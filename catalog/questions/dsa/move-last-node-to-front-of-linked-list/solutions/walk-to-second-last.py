def move_last_to_front(head):
    if head is None or head.next is None:
        return head
    prev = head
    while prev.next.next is not None:
        prev = prev.next
    last = prev.next
    prev.next = None
    last.next = head
    return last

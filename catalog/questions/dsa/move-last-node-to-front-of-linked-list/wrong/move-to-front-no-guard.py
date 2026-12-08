def move_last_to_front(head):
    # Wrong on purpose: walks one node too far when the list has a single node.
    if head is None:
        return None
    prev = head
    while prev.next.next is not None:
        prev = prev.next
    last = prev.next
    prev.next = None
    last.next = head
    return last

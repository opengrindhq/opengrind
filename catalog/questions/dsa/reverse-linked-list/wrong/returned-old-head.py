def reverse_list(head):
    # Wrong on purpose: reverses every link but returns the original head.
    previous = None
    current = head
    while current is not None:
        following = current.next
        current.next = previous
        previous = current
        current = following
    return head

def reverse(head):
    last = None
    while head:
        after = head.next
        head.next = last
        head.prev = after
        last, head = head, after
    return last

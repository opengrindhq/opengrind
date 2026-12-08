def reverse(head):
    last = None
    while head:
        after = head.next
        head.next = last

        last, head = head, after
    return last

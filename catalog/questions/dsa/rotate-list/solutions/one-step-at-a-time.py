def rotate_right(head, k):
    for shift in range(k):
        if head is None or head.next is None:
            return head
        prev = None
        tail = head
        while tail.next:
            prev = tail
            tail = tail.next
        prev.next = None
        tail.next = head
        head = tail
    return head

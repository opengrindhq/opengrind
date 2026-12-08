def reorder_list(head):
    node = head
    while node and node.next:
        prev = node
        while prev.next.next:
            prev = prev.next
        last = prev.next
        prev.next = None
        last.next = node.next
        node.next = last
        node = last.next

def sort_list(head):
    # Wrong on purpose: one bubble pass over the values, then stop.
    node = head
    while node is not None and node.next is not None:
        if node.val > node.next.val:
            node.val, node.next.val = node.next.val, node.val
        node = node.next
    return head

def remove_nodes(head):
    # Wrong on purpose: drop a node only when the node right after it is bigger.
    dummy = ListNode(0)
    dummy.next = head
    prev = dummy
    while prev.next is not None and prev.next.next is not None:
        if prev.next.val < prev.next.next.val:
            prev.next = prev.next.next
        else:
            prev = prev.next
    return dummy.next

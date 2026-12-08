def swap_nodes(head, k):
    first = head
    for _ in range(k - 1):
        first = first.next
    # The second node starts at the head. The scout runs ahead to the last node, and second moves with it.
    second = head
    scout = first
    while scout.next is not None:
        scout = scout.next
        second = second.next
    first.val, second.val = second.val, first.val
    return head

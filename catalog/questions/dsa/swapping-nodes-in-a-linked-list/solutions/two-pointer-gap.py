def swap_nodes(head, k):
    gap = k - 1  # the k-th node from the end is this many links before the last node
    first = head
    for taken in range(1, gap + 1):
        first = first.next
    # scout starts gap links ahead of second. They move together, so the gap never changes.
    scout = first
    second = head
    while scout.next is not None:
        scout = scout.next
        second = second.next
    first.val, second.val = second.val, first.val
    return head

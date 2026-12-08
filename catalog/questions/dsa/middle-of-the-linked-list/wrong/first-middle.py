def middle_node(head):
    # Wrong on purpose: stops while the fast pointer still has two nodes to go, so an even list gives the first middle.
    slow = head
    fast = head
    while fast.next and fast.next.next:
        slow = slow.next
        fast = fast.next.next
    return slow

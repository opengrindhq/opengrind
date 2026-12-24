def middle_node(head):
    # Wrong on purpose: stops as soon as fewer than two nodes are left after the fast pointer, so an even list gives the first middle.
    slow = head
    fast = head
    while fast.next and fast.next.next:
        slow = slow.next
        fast = fast.next.next
    return slow

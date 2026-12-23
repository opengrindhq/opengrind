def delete_middle(head: ListNode) -> ListNode:
    prev = None  # the node just before slow
    slow = fast = head
    while fast and fast.next:
        fast = fast.next.next
        prev = slow
        slow = slow.next
    if prev is None:  # one node: the middle is the head itself
        return head.next
    prev.next = slow.next
    return head

def delete_middle(head: ListNode) -> ListNode:
    slow = head
    fast = head
    prev = None
    while fast and fast.next:
        fast = fast.next.next
        prev = slow
        slow = slow.next
    if prev is None:
        return head.next
    prev.next = slow.next
    return head

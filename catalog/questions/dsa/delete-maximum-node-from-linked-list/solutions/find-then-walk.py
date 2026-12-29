def delete_max_node(head: ListNode) -> ListNode:
    largest = head.val
    node = head
    while node is not None:
        largest = max(largest, node.val)
        node = node.next
    if head.val == largest:
        return head.next
    prev = head
    while prev.next.val != largest:
        prev = prev.next
    prev.next = prev.next.next
    return head

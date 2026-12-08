def modified_list(nums: list[int], head: ListNode) -> ListNode:
    banned = set(nums)
    # Only the nodes after the head are checked.
    node = head
    while node and node.next:
        if node.next.val in banned:
            node.next = node.next.next
        else:
            node = node.next
    return head

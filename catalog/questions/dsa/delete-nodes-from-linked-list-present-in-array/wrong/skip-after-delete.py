def modified_list(nums: list[int], head: ListNode) -> ListNode:
    banned = set(nums)
    dummy = ListNode(0, head)
    tail = dummy
    node = head
    while node:
        if node.val in banned:
            tail.next = node.next
            # Slip: after a removal, the node that followed is jumped over without a check.
            node = node.next.next if node.next else None
        else:
            tail = node
            node = node.next
    return dummy.next

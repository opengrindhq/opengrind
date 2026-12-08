def modified_list(nums: list[int], head: ListNode) -> ListNode:
    banned = set(nums)
    # The dummy node sits in front of the head, so removing the head needs no special case.
    dummy = ListNode(0, head)
    tail = dummy
    node = head
    while node:
        if node.val in banned:
            tail.next = node.next
        else:
            tail = node
        node = node.next
    return dummy.next

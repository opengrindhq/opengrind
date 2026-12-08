def merge_nodes(head: ListNode) -> ListNode:
    opener = head                       # the zero that starts the group being summed
    total = 0
    cur = head.next
    while cur is not None:
        if cur.val == 0:
            opener.val = total          # this node now holds the group's sum
            total = 0
            if cur.next is None:        # the final zero is dropped
                opener.next = None
                break
            opener.next = cur
            opener = cur
        else:
            total += cur.val
        cur = cur.next
    return head

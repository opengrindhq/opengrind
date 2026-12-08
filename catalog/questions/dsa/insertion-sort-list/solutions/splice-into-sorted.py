def insertion_sort_list(head):
    dummy = ListNode(0, None)
    cur = head
    while cur is not None:
        nxt = cur.next
        prev = dummy
        while prev.next is not None and prev.next.val < cur.val:
            prev = prev.next
        cur.next = prev.next
        prev.next = cur
        cur = nxt
    return dummy.next

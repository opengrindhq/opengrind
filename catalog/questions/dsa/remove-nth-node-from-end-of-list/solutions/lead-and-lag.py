def remove_nth_from_end(head, n):
    dummy = ListNode(0)
    dummy.next = head
    lead = dummy
    lag = dummy
    for _ in range(n + 1):
        lead = lead.next
    while lead is not None:
        lead = lead.next
        lag = lag.next
    lag.next = lag.next.next
    return dummy.next

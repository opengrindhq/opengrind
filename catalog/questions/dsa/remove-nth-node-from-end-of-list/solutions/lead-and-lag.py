def remove_nth_from_end(head, n):
    dummy = ListNode(0, head)  # stands in front, so the first node has a node before it too
    lag = dummy
    lead = dummy
    for gap in range(1, n + 2):  # gap is how many links lead is ahead of lag
        lead = lead.next
    while lead is not None:  # both move, so the gap stays the same
        lag = lag.next
        lead = lead.next
    lag.next = lag.next.next
    return dummy.next

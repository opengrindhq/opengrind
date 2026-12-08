def common_odd_then_even(list1, list2):
    kept = []
    a, b = list1, list2
    while a and b:
        if a.val == b.val:
            kept.append(a.val)
            a = a.next
            b = b.next
        elif a.val < b.val:
            a = a.next
        else:
            b = b.next
    ordered = [v for v in kept if v % 2 == 1] + [v for v in kept if v % 2 == 0]
    dummy = ListNode(0, None)
    tail = dummy
    for v in ordered:
        tail.next = ListNode(v, None)
        tail = tail.next
    return dummy.next

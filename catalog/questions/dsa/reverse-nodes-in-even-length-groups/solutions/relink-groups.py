def reverse_even_length_groups(head):
    dummy = ListNode(0, head)
    prev = dummy
    size = 1
    while prev.next is not None:
        first = prev.next
        last = prev
        count = 0
        while count < size and last.next is not None:
            last = last.next
            count += 1
        after = last.next
        if count % 2 == 0:
            # Reverse the group in place, then hook it back in front of the rest of the list.
            new_head = after
            cur = first
            for _ in range(count):
                nxt = cur.next
                cur.next = new_head
                new_head = cur
                cur = nxt
            prev.next = new_head
            prev = first
        else:
            prev = last
        size += 1
    return dummy.next

def reverse_alternate(head):
    # Wrong on purpose: moved nodes keep their original order instead of being reversed.
    even_dummy = ListNode(0, None)
    even_tail = even_dummy
    odd_dummy = ListNode(0, None)
    odd_tail = odd_dummy
    node = head
    index = 0
    while node is not None:
        nxt = node.next
        node.next = None
        if index % 2 == 0:
            even_tail.next = node
            even_tail = node
        else:
            odd_tail.next = node
            odd_tail = node
        node = nxt
        index += 1
    even_tail.next = odd_dummy.next
    return even_dummy.next

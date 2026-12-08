def reverse_alternate(head):
    even_dummy = ListNode(0, None)
    even_tail = even_dummy
    odd_head = None
    node = head
    index = 0
    while node is not None:
        nxt = node.next
        if index % 2 == 0:
            even_tail.next = node
            even_tail = node
        else:
            node.next = odd_head
            odd_head = node
        node = nxt
        index += 1
    even_tail.next = odd_head
    return even_dummy.next

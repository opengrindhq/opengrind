def segregate_odd_even_nodes(head):
    odd_head = odd_tail = None
    even_head = even_tail = None
    node = head
    position = 1
    while node is not None:
        following = node.next
        if position % 2 == 1:
            if odd_tail is None:
                odd_head = node
            else:
                odd_tail.next = node
            odd_tail = node
        else:
            if even_tail is None:
                even_head = node
            else:
                even_tail.next = node
            even_tail = node
        node = following
        position += 1

    if even_tail is not None:
        even_tail.next = None
    if odd_tail is None:
        return even_head
    odd_tail.next = even_head
    return odd_head

def segregate_odd_even_nodes(head):
    odd_head = None
    even_head = None
    node = head
    while node is not None:
        following = node.next
        if node.val % 2 == 1:
            node.next = odd_head
            odd_head = node
        else:
            node.next = even_head
            even_head = node
        node = following

    if odd_head is None:
        return even_head
    tail = odd_head
    while tail.next is not None:
        tail = tail.next
    tail.next = even_head
    return odd_head

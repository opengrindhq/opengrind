def odd_even_list(head):
    odds, evens = [], []
    node = head
    while node:
        (odds if node.val % 2 else evens).append(node)
        node = node.next
    order = odds + evens
    for a, b in zip(order, order[1:]):
        a.next = b
    if order:
        order[-1].next = None
    return order[0] if order else None

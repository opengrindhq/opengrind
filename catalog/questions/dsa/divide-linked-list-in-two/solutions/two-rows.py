def split_alternating(head):
    first, second = [], []
    node = head
    place = 1
    while node:
        if place % 2 == 1:
            first.append(node)
        else:
            second.append(node)
        node = node.next
        place += 1
    for row in (first, second):
        for a, b in zip(row, row[1:]):
            a.next = b
        if row:
            row[-1].next = None
    return [first[0] if first else None, second[0] if second else None]

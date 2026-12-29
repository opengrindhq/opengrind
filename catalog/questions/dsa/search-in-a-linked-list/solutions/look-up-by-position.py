def search_list(head, k):
    length = 0
    node = head
    while node:
        length += 1
        node = node.next

    for position in range(length):
        node = head
        for link in range(position):
            node = node.next
        if node.val == k:
            return 1
    return 0

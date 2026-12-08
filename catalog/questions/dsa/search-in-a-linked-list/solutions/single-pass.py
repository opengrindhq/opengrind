def search_list(head, k):
    node = head
    while node:
        if node.val == k:
            return 1
        node = node.next
    return 0

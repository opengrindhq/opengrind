def search_list(head, k):
    # Wrong on purpose: the loop stops before the last node, so that node is never checked.
    node = head
    while node and node.next:
        if node.val == k:
            return 1
        node = node.next
    return 0

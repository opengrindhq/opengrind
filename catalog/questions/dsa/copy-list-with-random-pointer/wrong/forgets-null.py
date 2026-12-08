def copy_random_list(head):
    copies = {}
    node = head
    while node is not None:
        copies[node] = Node(node.val)
        node = node.next
    node = head
    while node is not None:
        copies[node].next = copies[node.next] if node.next is not None else None
        copies[node].random = copies[node.random]
        node = node.next
    return copies[head] if head is not None else None

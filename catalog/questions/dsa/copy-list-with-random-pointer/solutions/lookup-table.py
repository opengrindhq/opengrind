def copy_random_list(head):
    copies = {}  # each original node -> its copy
    node = head
    while node is not None:
        copy = Node(node.val)
        copies[node] = copy
        node = node.next
    copies[None] = None  # an empty link is copied as an empty link
    node = head
    while node is not None:
        copy = copies[node]
        copy.next = copies[node.next]
        copy.random = copies[node.random]
        node = node.next
    return copies[head]

def copy_random_list(head):
    copies, n = {None: None}, head
    while n:
        copies[n] = Node(n.val)
        n = n.next
    n = head
    while n:
        copies[n].next = copies[n.next]
        copies[n].random = copies[n.random]
        n = n.next
    return copies[head]

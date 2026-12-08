def flatten(head):
    # Wrong on purpose: re-links next and clears child, but never touches a prev pointer.
    def walk(node):
        last = None
        while node is not None:
            nxt = node.next
            if node.child is not None:
                child_last = walk(node.child)
                node.next = node.child
                node.child = None
                child_last.next = nxt
                last = child_last
            else:
                last = node
            node = nxt
        return last

    walk(head)
    return head

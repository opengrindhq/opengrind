def flatten(head):
    def walk(node):
        # Flattens the list that starts at node and returns the last node of the result.
        last = None
        while node is not None:
            nxt = node.next
            if node.child is not None:
                child_last = walk(node.child)
                node.next = node.child
                node.child.prev = node
                node.child = None
                child_last.next = nxt
                if nxt is not None:
                    nxt.prev = child_last
                last = child_last
            else:
                last = node
            node = nxt
        return last

    walk(head)
    return head

def flatten(head):
    def walk(node):
        # Flattens the list that starts at node, and returns the last node of the result.
        last = None
        while node is not None:
            rest = node.next  # save it: the splice overwrites this link
            if node.child is not None:
                first = node.child
                tail = walk(first)  # the child list is flat now, and ends at tail
                node.next = first
                first.prev = node
                node.child = None
                tail.next = rest
                if rest is not None:
                    rest.prev = tail
                last = tail
            else:
                last = node
            node = rest
        return last

    walk(head)
    return head

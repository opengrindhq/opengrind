def flatten(head):
    def walk(node):
        last = None
        while node:
            nxt = node.next
            if node.child:
                child_last = walk(node.child)
                node.next, node.child.prev = node.child, node
                node.child = None
                child_last.next = nxt
                if nxt:
                    nxt.prev = child_last
                last = child_last
            else:
                last = node
            node = nxt
        return last
    walk(head)
    return head

def flatten(head):
    def walk(node):
        last = None
        while node:
            nxt = node.next
            if node.child:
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

def flatten(head: Node) -> list[int]:
    # Wrong on purpose: reads each top-level chain in turn and never combines them.
    values = []
    node = head
    while node:
        chain = node
        while chain:
            values.append(chain.val)
            chain = chain.child
        node = node.next
    return values

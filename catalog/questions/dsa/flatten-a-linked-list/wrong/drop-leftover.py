def merge_chains(a: Node, b: Node) -> Node:
    # Join two sorted chains by relinking child pointers, taking the smaller front value first.
    head = tail = None
    while a and b:
        if a.val <= b.val:
            pick, a = a, a.child
        else:
            pick, b = b, b.child
        if tail is None:
            head = pick
        else:
            tail.child = pick
        tail = pick
    # Wrong on purpose: ends the joined chain here, so whatever is left in a or b is lost.
    tail.child = None
    return head


def flatten(head: Node) -> list[int]:
    chains = []
    node = head
    while node:
        chains.append(node)
        node = node.next
    while len(chains) > 1:
        paired = []
        for i in range(0, len(chains), 2):
            left = chains[i]
            if i + 1 < len(chains):
                right = chains[i + 1]
                paired.append(merge_chains(left, right))
            else:
                paired.append(left)  # no partner this round: carry it over
        chains = paired
    values = []
    node = chains[0] if chains else None
    while node:
        values.append(node.val)
        node = node.child
    return values

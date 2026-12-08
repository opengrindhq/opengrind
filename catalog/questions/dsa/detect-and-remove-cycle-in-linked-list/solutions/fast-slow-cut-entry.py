def remove_cycle(values: list[int], pos: int) -> list[int]:
    n = len(values)
    nodes = [ListNode(v, None) for v in values]
    for i in range(n - 1):
        nodes[i].next = nodes[i + 1]
    if pos >= 0:
        nodes[-1].next = nodes[pos]
    head = nodes[0]
    slow = fast = head
    while fast is not None and fast.next is not None:
        slow = slow.next
        fast = fast.next.next
        if slow is fast:
            entry, meet = head, slow
            while entry is not meet:
                entry, meet = entry.next, meet.next
            tail = entry
            while tail.next is not entry:
                tail = tail.next
            tail.next = None
            break
    result = []
    node = head
    for _ in range(n):
        result.append(node.val)
        node = node.next
    return result

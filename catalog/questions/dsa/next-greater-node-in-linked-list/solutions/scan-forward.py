def next_larger_nodes(head):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    answer = []
    for i, v in enumerate(values):
        found = 0
        for w in values[i + 1:]:
            if w > v:
                found = w
                break
        answer.append(found)
    return answer

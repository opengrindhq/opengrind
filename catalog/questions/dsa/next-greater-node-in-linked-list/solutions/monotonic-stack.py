def next_larger_nodes(head):
    values = read_values(head)
    answer = [0] * len(values)
    # Positions still waiting for a larger value. Their values never rise from bottom to top.
    waiting = []
    for i, v in enumerate(values):
        while waiting and values[waiting[-1]] < v:
            j = waiting.pop()
            answer[j] = v
        waiting.append(i)
    return answer


def read_values(head):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    return values

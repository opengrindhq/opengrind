def next_larger_nodes(head):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    answer = [0] * len(values)
    # Positions still waiting for a larger value. Their values get smaller from the bottom up.
    waiting = []
    for i, v in enumerate(values):
        while waiting and values[waiting[-1]] < v:
            answer[waiting.pop()] = v
        waiting.append(i)
    return answer

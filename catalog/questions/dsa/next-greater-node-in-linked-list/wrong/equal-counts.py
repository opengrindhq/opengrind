def next_larger_nodes(head):
    # Wrong on purpose: an equal value settles a waiting node, as if it were larger.
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    answer = [0] * len(values)
    waiting = []
    for i, v in enumerate(values):
        while waiting and values[waiting[-1]] <= v:
            answer[waiting.pop()] = v
        waiting.append(i)
    return answer

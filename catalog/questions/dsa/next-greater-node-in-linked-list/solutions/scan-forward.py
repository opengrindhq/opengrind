def next_larger_nodes(head):
    values = read_values(head)
    n = len(values)
    answer = [0] * n
    for i, v in enumerate(values):
        for j in range(i + 1, n):
            if values[j] > v:
                answer[i] = values[j]
                break
    return answer


def read_values(head):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    return values

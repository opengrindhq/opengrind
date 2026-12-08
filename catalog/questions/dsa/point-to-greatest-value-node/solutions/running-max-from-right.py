def greatest_to_right(head):
    values = []
    node = head
    while node:
        values.append(node.val)
        node = node.next
    result = [-1] * len(values)
    running = -1
    for i in range(len(values) - 1, -1, -1):
        result[i] = running
        running = max(running, values[i])
    return result
